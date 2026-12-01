namespace Bloxstrap.Enums
{
    public enum CursorType
    {
        [EnumSort(Order = 1)]
        [EnumName(FromTranslation = "Common.Default")]
        Default,

        [EnumSort(Order = 2)]
        macOS,

        [EnumSort(Order = 3)]
        Inverted,

        [EnumSort(Order = 4)]
        Accuracy,

        [EnumSort(Order = 5)]
        From2013,

        [EnumSort(Order = 6)]
        From2006
    }
}
