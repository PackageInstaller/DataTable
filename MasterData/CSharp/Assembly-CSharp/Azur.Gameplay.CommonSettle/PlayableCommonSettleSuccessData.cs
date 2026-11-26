namespace Azur.Gameplay.CommonSettle;

public readonly struct PlayableCommonSettleSuccessData(int starCount, bool showStar, string star1AudioName = null, string star2AudioName = null, string star3AudioName = null, string completeAudioName = null, bool playSettleAudio = false)
{
	public readonly int StarCount = starCount;

	public readonly bool ShowStar = showStar;

	public readonly string Star1AudioName = star1AudioName;

	public readonly string Star2AudioName = star2AudioName;

	public readonly string Star3AudioName = star3AudioName;

	public readonly string CompleteAudioName = completeAudioName;

	public readonly bool PlaySettleAudio = playSettleAudio;
}
