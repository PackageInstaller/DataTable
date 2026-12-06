using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class UI_RogueChooseEvent : UIBase
{
	public UILabel label_title;

	public UITexture texture_icon;

	public UITexture texture_iconBg;

	public UITexture texture_trim;

	[Header("故事界面")]
	public Transform trans_story;

	public UILabel label_desc;

	public UIScrollView scrollView;

	[Header("选项界面")]
	public Transform trans_choose;

	public UIGrid grid_choose;

	public UIComponent_RogueEvent[] rogueEvents = new UIComponent_RogueEvent[3];

	[Header("正文")]
	public Transform trans_content;

	public UILabel label_content;

	public UIScrollView scrollView_content;

	[Header("货币")]
	public UILabel label_coin;

	private Ctrl_Rogue _ctrl_rogue;

	private int _chooseIndex = -1;

	private ProtoData_Rogue_challengeStart__base _baseData;

	private GameData_RogueOptionalEvent _eventData;

	private string _eventContent = string.Empty;

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_RogueEvent_RefreshPanel>(CallBack_RefreshPanel);
		_ctrl_rogue = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Rogue>();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_RogueEvent_RefreshPanel>(CallBack_RefreshPanel);
	}

	public void CallBack_RefreshPanel(ProtoData_Rogue_challengeStart__base baseData)
	{
		_chooseIndex = -1;
		_baseData = baseData;
		if (_baseData == null)
		{
			return;
		}
		_eventData = Singleton<DataHub>.Get().GetData<GameData_RogueOptionalEvent>(_baseData.lastEventId);
		if (_eventData != null)
		{
			RefreshEventInfo();
			if (!string.IsNullOrEmpty(_eventData.MainContent))
			{
				RefreshStoryPanel();
			}
			else
			{
				RefreshChoosePanel();
			}
			RefreshCoin(baseData.bag.money);
		}
	}

	public void RefreshEventInfo()
	{
		GLMisc.SetText(label_title, _eventData.Name);
		GLMisc.SetUITexture(texture_icon, GLMisc.LoadUITexture(_eventData.Pic, "Rogue/event"));
		string[] array = _eventData.IconBg.Split("|");
		if (array.Length >= 2)
		{
			GLMisc.SetUITexture(texture_iconBg, GLMisc.LoadUITexture("eventBg" + array[0], "Rogue/eventBg"));
			GLMisc.SetUITexture(texture_trim, GLMisc.LoadUITexture("eventTrim" + array[1], "Rogue/eventBg"));
		}
	}

	public void RefreshStoryPanel()
	{
		GLMisc.SetActive(trans_story, in_enable: true);
		GLMisc.SetActive(trans_choose, in_enable: false);
		GLMisc.SetActive(trans_content, in_enable: false);
		GLMisc.SetText(label_desc, _eventData.MainContent);
		scrollView.ResetPosition();
	}

	public void RefreshChoosePanel()
	{
		GLMisc.SetActive(trans_story, in_enable: false);
		GLMisc.SetActive(trans_choose, in_enable: true);
		GLMisc.SetActive(trans_content, in_enable: false);
		int optionCount = GetOptionCount();
		if (optionCount == 1)
		{
			for (int i = 0; i < rogueEvents.Length; i++)
			{
				if (i == 1)
				{
					GLMisc.SetActive(rogueEvents[1], in_enable: true);
					rogueEvents[i].RefreshSelect(isSelect: false);
					rogueEvents[1].RefreshEvent(GetEventTitle(0), GetEventDesc(0), () =>
					{
						_chooseIndex = 0;
						rogueEvents[1].RefreshSelect(isSelect: true);
						GLMisc.PlayAnimation(rogueEvents[1].transform, "UI_RogueChooseEvent_button_choose", 1f, CheckShowContent);
					});
				}
				else
				{
					GLMisc.SetActive(rogueEvents[i], in_enable: false);
				}
			}
			return;
		}
		for (int num = 0; num < rogueEvents.Length; num++)
		{
			if (num < optionCount)
			{
				int index = num;
				GLMisc.SetActive(rogueEvents[num], in_enable: true);
				rogueEvents[num].RefreshEvent(GetEventTitle(index), GetEventDesc(index), () =>
				{
					if (_chooseIndex == -1)
					{
						_chooseIndex = index;
						RefreshSelect();
						GLMisc.PlayAnimation(rogueEvents[index].transform, "UI_RogueChooseEvent_button_choose", 1f, CheckShowContent);
					}
				});
				rogueEvents[num].RefreshSelect(isSelect: false);
			}
			else
			{
				GLMisc.SetActive(rogueEvents[num], in_enable: false);
			}
		}
		grid_choose.Reposition();
	}

	public void RefreshCoin(int coinNum)
	{
		GLMisc.SetText(label_coin, coinNum.ToString());
	}

	private void RefreshSelect()
	{
		for (int i = 0; i < rogueEvents.Length; i++)
		{
			rogueEvents[i].RefreshSelect(i == _chooseIndex);
		}
	}

	public void CB_ClickStory()
	{
		RefreshChoosePanel();
	}

	private void CheckShowContent()
	{
		_eventContent = GetEventContent(_chooseIndex);
		if (string.IsNullOrEmpty(_eventContent))
		{
			ChooseEvent();
		}
		else
		{
			ShowEventContent();
		}
	}

	public void ChooseEvent()
	{
		if (_chooseIndex != -1)
		{
			_ctrl_rogue.RP_ChooseEvent(_chooseIndex, null);
		}
	}

	private void ShowEventContent()
	{
		GLMisc.SetActive(trans_choose, in_enable: false);
		GLMisc.SetActive(trans_story, in_enable: false);
		GLMisc.SetActive(trans_content, in_enable: true);
		GLMisc.SetText(label_content, _eventContent);
		if (scrollView_content != null)
		{
			scrollView_content.ResetPosition();
		}
	}

	private string GetEventTitle(int index)
	{
		if (_eventData != null)
		{
			switch (index)
			{
			case 0:
				return _eventData.Option1Title;
			case 1:
				return _eventData.Option2Title;
			case 2:
				return _eventData.Option3Title;
			}
		}
		return string.Empty;
	}

	private string GetEventDesc(int index)
	{
		if (_eventData != null)
		{
			switch (index)
			{
			case 0:
				return _eventData.Option1Desc;
			case 1:
				return _eventData.Option2Desc;
			case 2:
				return _eventData.Option3Desc;
			}
		}
		return string.Empty;
	}

	private string GetEventContent(int index)
	{
		if (_eventData != null)
		{
			switch (index)
			{
			case 0:
				return _eventData.Option1Content;
			case 1:
				return _eventData.Option2Content;
			case 2:
				return _eventData.Option3Content;
			}
		}
		return string.Empty;
	}

	private int GetOptionCount()
	{
		int num = 0;
		if (_eventData != null)
		{
			if (_eventData.Option1 != 0)
			{
				num++;
			}
			if (_eventData.Option2 != 0)
			{
				num++;
			}
			if (_eventData.Option3 != 0)
			{
				num++;
			}
		}
		return num;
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
