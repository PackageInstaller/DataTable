namespace Utage;

internal class AdvCommandChangeSoundVolume : AdvCommand
{
	private string[] groups;

	private string label;

	private float volume;

	private float fadeTime;

	private float delay;

	public AdvCommandChangeSoundVolume(StringGridRow row)
		: base(row)
	{
		groups = ParseCellArray<string>(AdvColumnName.Arg1);
		volume = ParseCell<float>(AdvColumnName.Arg2);
		label = ParseCellOptional(AdvColumnName.Arg3, "");
		fadeTime = ParseCellOptional(AdvColumnName.Arg6, 0f);
		delay = ParseCellOptional(AdvColumnName.Arg7, 0f);
	}

	public override void DoCommand(AdvEngine engine)
	{
		if (groups.Length == 1 && groups[0] == "All")
		{
			engine.SoundManager.SetGroupVolume("Bgm", volume, fadeTime, delay);
			engine.SoundManager.SetGroupVolume("Ambience", volume, fadeTime, delay);
			engine.SoundManager.SetGroupVolume("Se", volume, fadeTime, delay);
			engine.SoundManager.SetGroupVolume("Voice", volume, fadeTime, delay);
		}
		else if (!string.IsNullOrEmpty(label))
		{
			Adx2Player[] componentsInChildren = engine.SoundManager.gameObject.GetComponentsInChildren<Adx2Player>();
			foreach (Adx2Player adx2Player in componentsInChildren)
			{
				if (adx2Player.name.Contains(label) && groups.Length == 1 && groups[0] == adx2Player.Group.name)
				{
					adx2Player.ChangeVolume(volume, fadeTime, delay);
				}
			}
		}
		else
		{
			string[] array = groups;
			foreach (string groupName in array)
			{
				engine.SoundManager.SetGroupVolume(groupName, volume, fadeTime, delay);
			}
		}
	}
}
