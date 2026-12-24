namespace VGame.Mono.Graphics
{
	[DisallowMultipleComponent]
	public sealed class StationSlotLightingBinding : MonoBehaviour
	{
		[Tooltip("站位模板内的零基槽位索引：A=0、B=1、C=2、D=3。")]
		public int SlotIndex = -1;

		[Tooltip("CEditorLightTemplate 表中的角色光照模板 ID。0 表示不配置。")]
		public int CharacterLightTemplateID;

		[Tooltip("角色光照模板资产。运行时直接读取该引用，确保依赖跟随站位模板打包。")]
		public CharacterLightData CharacterLightData;

		[Tooltip("可选的实时灯根节点。应位于站位模板的 LightingGroup 下，不要作为角色槽子节点。")]
		public GameObject RealtimeLightRoot;

		[Tooltip("是否启用该槽位关联的实时灯根节点。")]
		public bool EnableRealtimeLight = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[Tooltip("按天气/时刻条件生效的灯光模板列表。运行时按当前环境条件选取匹配项。")]
		public List<ConditionedLightTemplate> ConditionedLightTemplates = new List<ConditionedLightTemplate>();

		[Tooltip("按 CamTemplateID 条件生效的灯光模板列表。运行时优先匹配当前 Cutscene 的 CamTemplateID，命中后再走该项内的天气/时刻条件；未命中则回落到 ConditionedLightTemplates / CharacterLightData。")]
		public List<CamTemplateConditionedLightTemplate> CamTemplateConditionedLightTemplates = new List<CamTemplateConditionedLightTemplate>();

		private void OnEnable()
		{
			((StationSlotLightingBinding)(this)).RefreshRealtimeLightState();
		}

		public void RefreshRealtimeLightState()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((GameObject)(RealtimeLightRoot)).SetActive(((EnableRealtimeLight ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				if ((UnityEngine.Object)(RealtimeLightRoot) != (UnityEngine.Object)(null))
				{
					num = 0;
					continue;
				}
				return;
			}
		}
	}
}
