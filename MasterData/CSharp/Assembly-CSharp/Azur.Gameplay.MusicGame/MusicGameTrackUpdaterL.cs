namespace Azur.Gameplay.MusicGame;

public class MusicGameTrackUpdaterL : MusicGameTrackUpdaterSingle
{
	protected override bool FilterNote(MusicGameNoteConfig note)
	{
		return note.noteType == EMusicGameNoteType.Left;
	}
}
