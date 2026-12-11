namespace Meitou.Data.Gameplay.Combat;

/// <summary>
/// The six item grades 0 to 5 (prototype to masterwork): a weapon level's grade and a grade's quality. The one home of the weapon level cut-offs
/// (never write <c>level &lt; 16 ? 0 : level &lt; 36 ? 1 ...</c> inline) and of the grade quality table (never write <c>0 =&gt; 5, ...</c>).
/// </summary>
public static class ItemGrades
{
    /// <summary>
    /// The number of grades (0 to 5).
    /// </summary>
    public const int Count = 6;

    /// <summary>
    /// A weapon's grade by its model level (<c>FUN_1401625c0</c>, <b>Observed</b>): below 16, 36, 51, 66, up to 80, above 80.
    /// </summary>
    public static int WeaponGradeOf(int level) => level < 16 ? 0 : level < 36 ? 1 : level < 51 ? 2 : level < 66 ? 3 : level <= 80 ? 4 : 5;

    /// <summary>
    /// The item quality (per cent) of an armour grade (ArmourRarity 0 to 5): 5, 20, 40, 60, 80, 95; any other grade 20.
    /// </summary>
    public static int QualityPercentOfGrade(int grade) => grade switch { 0 => 5, 2 => 40, 3 => 60, 4 => 80, 5 => 95, _ => 20 };

    /// <summary>
    /// The quality fraction of an armour grade 0 to 5 (PROTOTYPE .. MASTER): 5, 20, 40, 60, 80, 95 per cent (docs/characters.md, <b>Verified</b>);
    /// any other grade 20. Written as its own float literals, not derived from <see cref="QualityPercentOfGrade"/>.
    /// </summary>
    public static float QualityFractionOfGrade(int grade) =>
        grade switch { 0 => 0.05f, 1 => 0.20f, 2 => 0.40f, 3 => 0.60f, 4 => 0.80f, 5 => 0.95f, _ => 0.20f };

    /// <summary>
    /// A new array of <see cref="QualityPercentOfGrade"/> for grades 0 to 5, for the tables indexed by grade.
    /// </summary>
    public static int[] QualityPercents()
    {
        var percents = new int[Count];
        for (int grade = 0; grade < Count; grade++) percents[grade] = QualityPercentOfGrade(grade);
        return percents;
    }
}
