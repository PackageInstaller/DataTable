namespace VGame.YIUI.CultivationSettlement
{
	public sealed class CultivationSettlement_TeamDataItem : CultivationSettlement_TeamDataItemBase
	{
		private Dictionary<int, CultivationAttribute> _attributeComponents;

		private CultivationSettlement_TeamDataItemData _data;

		public void InitializeData(CultivationSettlement_TeamDataItemData data)
		{
			int num = 0;
			cfg.ip_character.CIPCharacter value = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					Log.LogWarning((string)("[CultivationSettlement_TeamDataItem] 找不到角色配置，storyCharacterId: {0}"), (data.storyCharacterId));
					((TMP_Text)(((CultivationSettlement_TeamDataItemBase)(this)).u_ComText_CharacterNameTextMeshProUGUI)).text = (string)("未知角色");
					goto IL_0076;
				case 3:
					Log.LogError((string)("[TeamDataItem] u_ComIcon_HostImage 为空！角色: {0}"), (string)(((cfg.ip_character.CIPCharacter)(value)).Name));
					goto IL_0076;
				case 1:
					((ETTask)(((Image)(((CultivationSettlement_TeamDataItemBase)(this)).u_ComIcon_HostImage)).SetCharacterIconByIP((cfg.ip_character.IPCharacterEnum)(data.storyCharacterId), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (ECharacterIconSize)(1)))).Coroutine();
					goto IL_0076;
				default:
					_data = data;
					((GameObject)(((UnityEngine.Component)(((CultivationSettlement_TeamDataItemBase)(this)).u_ComCaptainRectTransform)).gameObject)).SetActive(((data.isCaptain ? ((byte)1) : ((byte)0))) != 0);
					num = (((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).DataMap.TryGetValue((cfg.ip_character.IPCharacterEnum)data.storyCharacterId, out value) ? 5 : 4);
					break;
				case 5:
					((TMP_Text)(((CultivationSettlement_TeamDataItemBase)(this)).u_ComText_CharacterNameTextMeshProUGUI)).text = (string)(((cfg.ip_character.CIPCharacter)(value)).Name);
					num = ((!(UnityEngine.Object)(((CultivationSettlement_TeamDataItemBase)(this)).u_ComIcon_HostImage) != (UnityEngine.Object)(null)) ? 3 : 1);
					break;
				case 2:
					{
						((CultivationSettlement_TeamDataItem)(this)).UpdateAttributeComponent((cfg.Cultivation.EAttributeType)(0), (data.willpower), (data.willpowerGrowth));
						((CultivationSettlement_TeamDataItem)(this)).UpdateAttributeComponent((cfg.Cultivation.EAttributeType)(ExprUtility.Xor((-2097817526), (-2097817525))), (data.logic), (data.logicGrowth));
						((CultivationSettlement_TeamDataItem)(this)).UpdateAttributeComponent((cfg.Cultivation.EAttributeType)(2), (data.perception), (data.perceptionGrowth));
						return;
					}
					IL_0076:
					num = 2;
					break;
				}
			}
		}

		private void UpdateAttributeComponent(cfg.Cultivation.EAttributeType type, int value, int growth)
		{
			int num = 0;
			CultivationAttribute value2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((_attributeComponents == null) ? 2 : 1);
					break;
				case 4:
					((CultivationAttribute)(value2)).Update((cfg.Cultivation.EAttributeType)((int)type), (value - growth));
					return;
				case 1:
					num = ((!_attributeComponents.TryGetValue((int)type, out value2) || value2 == null) ? 3 : 4);
					break;
				case 2:
					Log.LogError((string)("[CultivationSettlement_TeamDataItem] _attributeComponents 未初始化"));
					return;
				case 3:
					Log.LogWarning((string)("[CultivationSettlement_TeamDataItem] 属性组件为空，类型: {0}"), (cfg.Cultivation.EAttributeType)((int)type));
					return;
				}
			}
		}

		protected override void Initialize()
		{
			_attributeComponents = new Dictionary<int, CultivationAttribute>
			{
				{
					ExprUtility.Multiply((-1691519837), (0)),
					((CultivationSettlement_TeamDataItemBase)(this)).u_UIAttribute_1
				},
				{
					1,
					((CultivationSettlement_TeamDataItemBase)(this)).u_UIAttribute_2
				},
				{
					2,
					((CultivationSettlement_TeamDataItemBase)(this)).u_UIAttribute_3
				}
			};
		}
	}
}
