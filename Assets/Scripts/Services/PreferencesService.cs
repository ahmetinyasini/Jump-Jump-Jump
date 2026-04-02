using UnityEngine;

public static class PreferencesService
{
    public static float GetMaxScore() => PlayerPrefs.GetFloat(PreferencesConstants.MAX_SCORE);
    public static void SetMaxScore(float score) => PlayerPrefs.SetFloat(PreferencesConstants.MAX_SCORE, score);
}
public static class PreferencesConstants
{
    public static readonly string MAX_SCORE = "MaxScore";
}