using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UI_GuideBook : UIBase
{
	private static int POINT_SIZE_SMALL = 21;

	private static int POINT_SIZE_BIG = 28;

	private static float POINT_GREY_ALPHA = 89f / 255f;

	[Header("详细信息")]
	public UILabel label_name;

	public UITexture texture_desc;

	public UILabel label_descMC;

	public UILabel label_descTL;

	[Header("按钮组")]
	public Transform trans_pageGroup;

	public UIGrid grid_point;

	public UI2DSprite[] sprite_points = new UI2DSprite[4];

	[Header("底部按钮")]
	public DEffect_Toggle dEffect_Toggle;

	[Header("红点")]
	public Transform[] trans_typeRedList;

	[Header("列表")]
	public NewCommonLoopScrollList loopScrollList;

	private List<GameData_AttributeDescription> _alldescList = new List<GameData_AttributeDescription>();

	private List<GameData_GuideBook> _allBookList = new List<GameData_GuideBook>();

	private int _currTopPage;

	private int _guideBookType;

	private int _currSelectIndex;

	private UIComponent_GuideBookItem _currSelectItem;

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_GuideBook_RewardGet>(RefreshGuideBookRewardTypeRed);
		loopScrollList.refreshFunc = RefreshBookItem;
		SwitchPanel(GuideBookType.Battle);
		RefreshGuideBookRewardTypeRed();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_GuideBook_RewardGet>(RefreshGuideBookRewardTypeRed);
		Singleton<GuideBookManager>.Get().ShowRewardList();
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_GuideBookText1", PrefabName);
	}

	public void SwitchPanel(GuideBookType type)
	{
		_guideBookType = (int)type;
		_allBookList.Clear();
		List<GameData_GuideBook> guideBooks = DataMisc.GetGuideBooks(_guideBookType);
		for (int i = 0; i < guideBooks.Count; i++)
		{
			if (Singleton<SystemOpenManager>.Get().IsSystemOpen((EnumSystemOpen)guideBooks.get_Item(i).SystemOpen))
			{
				_allBookList.Add(guideBooks.get_Item(i));
			}
		}
		_currSelectIndex = 0;
		loopScrollList.RefreshList(_allBookList.Count);
		RefreshTopPanel();
	}

	public void RefreshBookItem(int dataIndex, Transform trans)
	{
		if (dataIndex >= _allBookList.Count)
		{
			return;
		}
		UIComponent_GuideBookItem compItem = trans.GetComponent<UIComponent_GuideBookItem>();
		if (!(compItem == null))
		{
			GameData_GuideBook gameData_GuideBook = _allBookList.get_Item(dataIndex);
			compItem.RefreshData(gameData_GuideBook, () =>
			{
				_currSelectItem.RefreshSelect(select: false);
				_currSelectIndex = dataIndex;
				_currSelectItem = compItem;
				_currSelectItem.RefreshSelect(select: true);
				RefreshTopPanel();
			});
			bool isRed = Singleton<RedManager>.Get().IsGuideBookCanGetReward(gameData_GuideBook.Type, gameData_GuideBook.ID);
			compItem.RefreshRedPoint(isRed);
			if (dataIndex == _currSelectIndex)
			{
				compItem.RefreshSelect(select: true);
				_currSelectItem = compItem;
			}
			else
			{
				compItem.RefreshSelect(select: false);
			}
		}
	}

	private void RefreshTopPanel()
	{
		if (_currSelectIndex < _allBookList.Count)
		{
			GameData_GuideBook gameData_GuideBook = _allBookList.get_Item(_currSelectIndex);
			_alldescList = DataMisc.GetAttributeDescriptions(gameData_GuideBook.ID);
			if (_alldescList.Count != 0)
			{
				_currTopPage = 0;
				InitPointGroup();
				RefreshPointGroup();
				RefreshAttributeDesc();
			}
		}
	}

	private void InitPointGroup()
	{
		int count = _alldescList.Count;
		if (count <= 1)
		{
			GLMisc.SetActive(trans_pageGroup, in_enable: false);
			return;
		}
		GLMisc.SetActive(trans_pageGroup, in_enable: true);
		for (int i = 0; i < sprite_points.Length; i++)
		{
			if (count <= i)
			{
				GLMisc.SetActive(sprite_points[i], in_enable: false);
			}
			else
			{
				GLMisc.SetActive(sprite_points[i], in_enable: true);
			}
		}
		grid_point.Reposition();
	}

	private void RefreshAttributeDesc()
	{
		if (_currTopPage < 0 || _currTopPage > _alldescList.Count - 1)
		{
			return;
		}
		GameData_AttributeDescription gameData_AttributeDescription = _alldescList.get_Item(_currTopPage);
		if (gameData_AttributeDescription != null)
		{
			GLMisc.SetText(label_name, gameData_AttributeDescription.Name);
			if (!string.IsNullOrEmpty(gameData_AttributeDescription.ImgDesc))
			{
				GLMisc.SetActive(texture_desc, in_enable: true);
				GLMisc.SetUITexture(texture_desc, GLMisc.LoadUITexture(gameData_AttributeDescription.ImgDesc, "AttributeDescription"));
			}
			else
			{
				GLMisc.SetActive(texture_desc, in_enable: false);
			}
			string text = GLMisc.ReplaceSpace(gameData_AttributeDescription.Desc);
			if (IsDescUseMiddle(label_descMC.trueTypeFont, gameData_AttributeDescription.Desc))
			{
				GLMisc.SetText(label_descMC, text);
				GLMisc.SetText(label_descTL, string.Empty);
			}
			else
			{
				GLMisc.SetText(label_descMC, string.Empty);
				GLMisc.SetText(label_descTL, text);
			}
		}
	}

	private void RefreshPointGroup()
	{
		for (int i = 0; i < sprite_points.Length; i++)
		{
			if (i == _currTopPage)
			{
				sprite_points[i].width = POINT_SIZE_BIG;
				sprite_points[i].height = POINT_SIZE_BIG;
				sprite_points[i].alpha = 1f;
			}
			else
			{
				sprite_points[i].width = POINT_SIZE_SMALL;
				sprite_points[i].height = POINT_SIZE_SMALL;
				sprite_points[i].alpha = POINT_GREY_ALPHA;
			}
		}
		if (_currTopPage == _alldescList.Count - 1)
		{
			CheckGuideBookRewardGet();
		}
	}

	public void CallBack_ClickSystemBtn()
	{
		dEffect_Toggle.SwitchTo(0, () =>
		{
			SwitchPanel(GuideBookType.System);
		});
	}

	public void CallBack_ClickBattleBtn()
	{
		dEffect_Toggle.SwitchTo(1, () =>
		{
			SwitchPanel(GuideBookType.Battle);
		});
	}

	public void CallBack_ClickPlayBtn()
	{
		dEffect_Toggle.SwitchTo(2, () =>
		{
			SwitchPanel(GuideBookType.Play);
		});
	}

	public void CallBack_ClickLeftBtn()
	{
		if (_currTopPage > 0)
		{
			_currTopPage--;
			RefreshPointGroup();
			RefreshAttributeDesc();
		}
	}

	public void CallBack_ClickRightBtn()
	{
		if (_currTopPage < _alldescList.Count - 1)
		{
			_currTopPage++;
			RefreshPointGroup();
			RefreshAttributeDesc();
		}
	}

	private void CheckGuideBookRewardGet()
	{
		if (_currSelectIndex < _allBookList.Count)
		{
			GameData_GuideBook gameData_GuideBook = _allBookList.get_Item(_currSelectIndex);
			if (!Singleton<GuideBookManager>.Get().IsGuideBookRewardGetted(gameData_GuideBook.ID))
			{
				Singleton<GuideBookManager>.Get().RequestGetGuideBookReward(gameData_GuideBook.ID);
			}
			_currSelectItem.RefreshRedPoint(isRed: false);
		}
	}

	private bool IsDescUseMiddle(Font font, string str)
	{
		string[] array = str.Split("^^");
		int num = array.Length;
		for (int i = 0; i < array.Length; i++)
		{
			int stringWidthByFont = GLMisc.GetStringWidthByFont(font, array[i], 32);
			if (stringWidthByFont >= 910)
			{
				num += Mathf.CeilToInt((float)stringWidthByFont / 910f);
			}
		}
		return num <= 3;
	}

	private void RefreshGuideBookRewardTypeRed()
	{
		for (int i = 0; i < trans_typeRedList.Length; i++)
		{
			bool active = Singleton<RedManager>.Get().IsGuideBookAnyRewardCanGetInType(i);
			GLMisc.SetRedPoint(trans_typeRedList[i], active);
		}
	}

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}
}
