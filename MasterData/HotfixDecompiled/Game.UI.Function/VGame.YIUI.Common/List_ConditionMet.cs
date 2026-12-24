namespace VGame.YIUI.Common
{
	public sealed class List_ConditionMet : List_ConditionMetBase
	{
		private PooledUIElementCollection<Item_ConditionMet> m_Items;

		protected override void Initialize()
		{
			m_Items = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_ConditionMet>((UIBase)(this));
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

		public void SetData(string header, IReadOnlyList<ConditionMetLineData> lines, string footer)
		{
			int num = 1;
			IReadOnlyList<ConditionMetLineData> readOnlyList = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				default:
				{
					List_ConditionMet.SetText((TextMeshProUGUI)(((List_ConditionMetBase)(this)).u_ComTxtTextMeshProUGUI), (string)(header));
					bool flag = (string.IsNullOrEmpty(footer) ? 1 : 0) == 0;
					((GameObject)(((UnityEngine.Component)(((List_ConditionMetBase)(this)).u_ComTipsRectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					List_ConditionMet.SetText((TextMeshProUGUI)(((List_ConditionMetBase)(this)).u_ComTxtTextMeshProUGUI_1), (string)(footer));
					obj = lines;
					if (obj == null)
					{
						readOnlyList = (IReadOnlyList<ConditionMetLineData>)obj;
						num = 0;
						break;
					}
					goto IL_00a0;
				}
				case 0:
					obj = Array.Empty<ConditionMetLineData>();
					goto IL_00a0;
				case 2:
					{
						((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<ConditionMetLineData>)(readOnlyList), (PooledUIElementCollection<Item_ConditionMet>)(m_Items), (Action<ConditionMetLineData, Item_ConditionMet, int>)(new Action<ConditionMetLineData, Item_ConditionMet, int>(SetItemData)), (RectTransform)(((List_ConditionMetBase)(this)).u_ComList_ConditionMetYIUIMatchUIElementSlot.rectTransform), (default)))).Coroutine();
						return;
					}
					IL_00a0:
					readOnlyList = (IReadOnlyList<ConditionMetLineData>)obj;
					num = 2;
					break;
				}
			}
		}

		private static void SetText(TextMeshProUGUI txt, string text)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
				{
					bool flag = (string.IsNullOrEmpty(text) ? 1 : 0) == 0;
					((GameObject)(((UnityEngine.Component)(txt)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					if (flag)
					{
						break;
					}
					return;
				}
				case 0:
					((TMP_Text)(txt)).SetTextWithStyle((ETextStyle)(1), (string)(text), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				}
				num = 0;
			}
		}

		private static void SetItemData(ConditionMetLineData data, Item_ConditionMet item, int index)
		{
			((Item_ConditionMet)(item)).SetData((data));
		}
	}
}
