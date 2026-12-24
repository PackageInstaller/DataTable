namespace cfg.PresetTeam
{
	[Serializable]
	public sealed class CPlayerTeamConf : CPresetTeamConf
	{
		public const int __ID__ = -2034078637;

		public CPlayerTeamConf(ByteBuf _buf)
			: base(_buf)
		{
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
		}

		public static CPlayerTeamConf DeserializeCPlayerTeamConf(ByteBuf _buf)
		{
			return new CPlayerTeamConf(_buf);
		}

		public override int GetTypeId()
		{
			return -2034078637;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.PresetTeam.CPresetTeamConf)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.PresetTeam.CPresetTeamConf)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[13];
			array[0] = "{ Id:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.PresetTeam.CPresetTeamConf)(this)).Id.ToString();
			array[2] = ",Name:";
			array[3] = ((cfg.PresetTeam.CPresetTeamConf)(this)).Name;
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",BoardFile:";
			array[5] = ((cfg.PresetTeam.CPresetTeamConf)(this)).BoardFile;
			array[6] = ",TeamName:";
			array[7] = ((cfg.PresetTeam.CPresetTeamConf)(this)).TeamName;
			array[8] = ",FanNum:";
			array[9] = ((cfg.PresetTeam.CPresetTeamConf)(this)).FanNum.ToString();
			array[10] = ",WinRate:";
			array[11] = ((cfg.PresetTeam.CPresetTeamConf)(this)).WinRate.ToString();
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ((cfg.PresetTeam.CPresetTeamConf)(this)).Name.ToString();
		}
	}
}
