namespace Azur.Gameplay.MusicGame;

public class MusicGameTrackUpdaterR : MusicGameTrackUpdaterSingle
{
	protected override bool FilterNote(MusicGameNoteConfig note)
	{
		return note.noteType == EMusicGameNoteType.Right;
	}
}
