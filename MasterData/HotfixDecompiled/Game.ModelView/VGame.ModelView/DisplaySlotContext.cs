namespace VGame.ModelView
{
	public class DisplaySlotContext
	{
		public int SlotIndex { get; }

		public int CharacterID { get; set; } = -1;

		public EDisplayAnimState AnimState { get; set; }

		public Dictionary<EDisplayAnimState, string> CutscenePaths { get; } = new Dictionary<EDisplayAnimState, string>();

		public Dictionary<EDisplayAnimState, string> StationTemplatePaths { get; } = new Dictionary<EDisplayAnimState, string>();

		public Cutscene Cutscene { get; set; }

		public DisplaySlotContext(int slotIndex)
		{
			SlotIndex = slotIndex;
		}

		public void SetState(EDisplayAnimState state, string cutscenePath, string stationTemplatePath = null)
		{
						goto __obf_state_953_default;
			__obf_state_953_3:
				((DisplaySlotContext)(this)).CutscenePaths[state] = cutscenePath;
				goto __obf_state_953_1;
			__obf_state_953_1:
				if (!string.IsNullOrEmpty(stationTemplatePath))
				{
					goto __obf_state_953_0;
				}
				return;
			__obf_state_953_0:
				((DisplaySlotContext)(this)).StationTemplatePaths[state] = stationTemplatePath;
				return;
			__obf_state_953_default:
				if (string.IsNullOrEmpty(cutscenePath))
				{
					return;
				}
				goto __obf_state_953_3;


		}

		public bool NodeOwnsStationTemplate(EDisplayAnimState state)
		{
			return ((DisplaySlotContext)(this)).StationTemplatePaths.ContainsKey(state);
		}
	}
}
