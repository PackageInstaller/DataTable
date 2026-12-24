namespace VGame.YIUI.PVPBattleRecordDetails
{
	public sealed class Item_CharacterAttri_Value : Item_CharacterAttri_ValueBase
	{
		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		public void SetCharacterAttriData(string name, string valueText)
		{
			((Item_CharacterAttri_ValueBase)(this)).ApplyStateValueColor((Item_CharacterAttri_ValueBase.EValueColor)(0));
			((TMP_Text)(((Item_CharacterAttri_ValueBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).SetText((string)(name), (((byte)(1))) != 0);
			((TMP_Text)(((Item_CharacterAttri_ValueBase)(this)).u_ComTxt_ValueTextMeshProUGUI)).SetText((string)(valueText), (((byte)(1))) != 0);
		}

		public void SetBonusAttriData(string name, string valueText)
		{
			((Item_CharacterAttri_ValueBase)(this)).ApplyStateValueColor((Item_CharacterAttri_ValueBase.EValueColor)(1));
			((TMP_Text)(((Item_CharacterAttri_ValueBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).SetText((string)(name), (((byte)(1))) != 0);
			((TMP_Text)(((Item_CharacterAttri_ValueBase)(this)).u_ComTxt_ValueTextMeshProUGUI)).SetText((string)(valueText), (((byte)(1))) != 0);
		}
	}
}
