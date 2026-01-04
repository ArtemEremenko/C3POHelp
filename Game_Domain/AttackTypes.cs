namespace C3POHelp.Game_Domain;

public enum AttakResult
{
    Success, // damage inflicted
    Failed, // Attak Failed any reason
    NotAllowed, // Attak not allowed by ane reason right now
    MissingTarget // no any target is selected or target is null
}