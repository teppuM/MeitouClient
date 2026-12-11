namespace Meitou.Simulation.Ai;

/// <summary>
/// The engine-acted goal sources' pick caches (<see cref="IDutyGoal"/>): a finder's pick per slot, kept by the serial look for the think to read and
/// valid only while the character that looked still stands in its slot. The one way to prune and read such a cache; never loop for stale slots or
/// test <c>pick.Id == ask.Id</c> inline.
/// </summary>
internal static class SlotPicks
{
    /// <summary>
    /// Drops the picks in <paramref name="picks"/> whose looker no longer stands in their slot.
    /// </summary>
    public static void Prune<T>(CharacterTable table, SortedDictionary<int, T> picks, Func<T, CharacterId> looker)
    {
        if (picks.Count == 0) return;

        List<int>? stale = null;
        foreach (var (slot, pick) in picks)
        {
            if (!table.TryResolveNext(looker(pick), out int at) || at != slot) (stale ??= []).Add(slot);
        }

        if (stale is null) return;

        foreach (int slot in stale) picks.Remove(slot);
    }

    /// <summary>
    /// The asker's pick in <paramref name="picks"/>; null for none or another character's.
    /// </summary>
    public static T? PickOf<T>(SortedDictionary<int, T> picks, in DutyAsk ask, Func<T, CharacterId> looker) where T : struct =>
        picks.TryGetValue(ask.Slot, out var pick) && looker(pick) == ask.Id ? pick : null;
}
