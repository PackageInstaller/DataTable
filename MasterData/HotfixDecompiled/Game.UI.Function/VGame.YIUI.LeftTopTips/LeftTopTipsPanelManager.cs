namespace VGame.YIUI.LeftTopTips
{
	public static class LeftTopTipsPanelManager
	{
		private static readonly Dictionary<ELeftTopTips, Queue<ILeftTopTipsItem>> _tipsPoolDic = new Dictionary<ELeftTopTips, Queue<ILeftTopTipsItem>>
		{
			{
				(ELeftTopTips)(1),
				new Queue<ILeftTopTipsItem>()
			},
			{
				(ELeftTopTips)(0),
				new Queue<ILeftTopTipsItem>()
			},
			{
				(ELeftTopTips)2,
				new Queue<ILeftTopTipsItem>()
			},
			{
				(ELeftTopTips)3,
				new Queue<ILeftTopTipsItem>()
			}
		};

		private static readonly YIUIFramework.ObjectPool<CultivationInquiryCompleteData> CultivationInquiryCompleteDataPool = new YIUIFramework.ObjectPool<CultivationInquiryCompleteData>(OnTipsDataGet, OnTipsDataRelease);

		private static readonly YIUIFramework.ObjectPool<CultivationInquiryProgressData> CultivationInquiryProgressDataPool = new YIUIFramework.ObjectPool<CultivationInquiryProgressData>(OnTipsDataGet, OnTipsDataRelease);

		private static readonly YIUIFramework.ObjectPool<IconTextTipsData> IconTextTipsDataPool = new YIUIFramework.ObjectPool<IconTextTipsData>(OnTipsDataGet, OnTipsDataRelease);

		private static readonly YIUIFramework.ObjectPool<IconTextTipsData> AAIconTextTipsDataPool = new YIUIFramework.ObjectPool<IconTextTipsData>(OnTipsDataGet, OnTipsDataRelease);

		public static LeftTopTipsDataBase GetTipsData(ELeftTopTips type)
		{
			int num;
			switch (type)
			{
			case ELeftTopTips.IconTextTips:
				num = 0;
				goto IL_000b;
			case ELeftTopTips.AAIconTextTips:
				num = 2;
				goto IL_000b;
			case ELeftTopTips.CultivationInquiryCompleteTips:
				num = 3;
				goto IL_000b;
			case ELeftTopTips.CultivationInquiryProgressTips:
				num = 1;
				goto IL_000b;
			default:
				{
					return null;
				}
				IL_000b:
				return num switch
				{
					0 => (LeftTopTipsDataBase)((YIUIFramework.ObjectPool<IconTextTipsData>)(IconTextTipsDataPool)).Get(), 
					2 => ((YIUIFramework.ObjectPool<IconTextTipsData>)(AAIconTextTipsDataPool)).Get(), 
					3 => ((YIUIFramework.ObjectPool<CultivationInquiryCompleteData>)(CultivationInquiryCompleteDataPool)).Get(), 
					_ => ((YIUIFramework.ObjectPool<CultivationInquiryProgressData>)(CultivationInquiryProgressDataPool)).Get(), 
				};
			}
		}

		public static void ReleaseTipsData(ELeftTopTips type, LeftTopTipsDataBase data)
		{
			int num;
			switch (type)
			{
			default:
				return;
			case ELeftTopTips.IconTextTips:
				num = 3;
				break;
			case ELeftTopTips.AAIconTextTips:
				num = 1;
				break;
			case ELeftTopTips.CultivationInquiryCompleteTips:
				num = 2;
				break;
			case ELeftTopTips.CultivationInquiryProgressTips:
				num = 0;
				break;
			}
			switch (num)
			{
			default:
				((YIUIFramework.ObjectPool<CultivationInquiryProgressData>)(CultivationInquiryProgressDataPool)).Release((CultivationInquiryProgressData)(data as CultivationInquiryProgressData));
				break;
			case 3:
				((YIUIFramework.ObjectPool<IconTextTipsData>)(IconTextTipsDataPool)).Release((IconTextTipsData)(data as IconTextTipsData));
				break;
			case 2:
				((YIUIFramework.ObjectPool<CultivationInquiryCompleteData>)(CultivationInquiryCompleteDataPool)).Release((CultivationInquiryCompleteData)(data as CultivationInquiryCompleteData));
				break;
			case 1:
				((YIUIFramework.ObjectPool<IconTextTipsData>)(IconTextTipsDataPool)).Release((IconTextTipsData)(data as IconTextTipsData));
				break;
			}
		}

		public static ILeftTopTipsItem GetTips(ELeftTopTips type)
		{
			int num = 3;
			Queue<ILeftTopTipsItem> value = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return LeftTopTipsPanelManager.CreateItem((ELeftTopTips)((int)type));
				case 1:
					num = ((value.Count == 0) ? 0 : 4);
					break;
				default:
					num = (_tipsPoolDic.TryGetValue(type, out value) ? 1 : 2);
					break;
				case 4:
					return value.Dequeue();
				case 2:
					Log.Error((string)($"{type}未注册!!"));
					return null;
				}
			}
		}

		public static void ReleaseTips(ELeftTopTips type, ILeftTopTipsItem item)
		{
			int num = 2;
			Queue<ILeftTopTipsItem> value = default;
			while (true)
			{
				switch (num)
				{
				default:
					((ILeftTopTipsItem)(item)).Reset();
					num = (_tipsPoolDic.TryGetValue(type, out value) ? 1 : 0);
					break;
				case 1:
					value.Enqueue(item);
					return;
				case 0:
					_tipsPoolDic.Add(type, new Queue<ILeftTopTipsItem>());
					_tipsPoolDic[type].Enqueue(item);
					return;
				}
			}
		}

		public static void ClearTips()
		{
			switch (0)
			{
			default:
			{
				Dictionary<ELeftTopTips, Queue<ILeftTopTipsItem>>.ValueCollection.Enumerator enumerator = _tipsPoolDic.Values.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return;
							}
							break;
						}
						enumerator.Current.Clear();
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		private static ILeftTopTipsItem CreateItem(ELeftTopTips itemType)
		{
			int num;
			switch (itemType)
			{
			case ELeftTopTips.IconTextTips:
				num = 2;
				goto IL_000b;
			case ELeftTopTips.CultivationInquiryCompleteTips:
				num = 3;
				goto IL_000b;
			case ELeftTopTips.AAIconTextTips:
				num = 0;
				goto IL_000b;
			case ELeftTopTips.CultivationInquiryProgressTips:
				num = 1;
				goto IL_000b;
			default:
				{
					return null;
				}
				IL_000b:
				return num switch
				{
					0 => (ILeftTopTipsItem)LeftTopTipsPanelManager.CreateItem<IconTextTips>((string)("VGameUI/LeftTopTips/Prefabs/DependentRes/IconTextTips.prefab")), 
					3 => LeftTopTipsPanelManager.CreateItem<CultivationInquiryCompleteTips>((string)("VGameUI/LeftTopTips/Prefabs/DependentRes/CultivationInquiryCompleteTips.prefab")), 
					2 => LeftTopTipsPanelManager.CreateItem<IconTextTips>((string)("VGameUI/LeftTopTips/Prefabs/DependentRes/IconTextTips.prefab")), 
					_ => LeftTopTipsPanelManager.CreateItem<CultivationInquiryProgressTips>((string)("VGameUI/LeftTopTips/Prefabs/DependentRes/CultivationInquiryProgressTips.prefab")), 
				};
			}
		}

		private static T CreateItem<T>(string assPath) where T : UIBase
		{
			return YIUIFactory.CreateCommon<T>(((YIUILoader)(YIUILoader.Instance)).InstantiateGameObject((string)(assPath)));
		}

		private static void OnTipsDataGet(LeftTopTipsDataBase data)
		{
			((LeftTopTipsDataBase)(data)).OnGet();
		}

		private static void OnTipsDataRelease(LeftTopTipsDataBase data)
		{
			((LeftTopTipsDataBase)(data)).OnRelease();
		}
	}
}
