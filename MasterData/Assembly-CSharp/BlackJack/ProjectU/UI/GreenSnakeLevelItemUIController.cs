using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GreenSnakeLevelItemUIController : UIControllerBase
{
	public ConfigDataUnrealSeaInfo ConfSeaInfo;

	public int m_error;

	[AutoBind("./Item", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_btnCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_itemCtrl;

	[AutoBind("./Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_item;

	[AutoBind("./Item/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./Item/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	[AutoBind("./Item/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_redMark;

	[AutoBind("./Item/Repeat", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_repeat;

	public bool IsUnLock { get; private set; }

	public bool IsComplete { get; private set; }

	public int Index { get; private set; }

	public bool IsSelect { get; private set; }

	public event Action<GreenSnakeLevelItemUIController> EventOnClickCb;

	public void ShowItem(ConfigDataUnrealSeaInfo _1, int _1)
	{
		ConfSeaInfo = _1;
		Index = _1;
		m_error = 0;
		ILBOperationalActivityBase snakeActivityInfo = GreenSnakeUtils.GetSnakeActivityInfo();
		IsUnLock = GameStaticVar.gamePlayer._0024PzD(snakeActivityInfo._0024pIe(), _1.ID, out m_error);
		IsComplete = GameStaticVar.gamePlayer._0024OzD(_1.ID);
		ShowInternal();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btnCtrl.onClick.AddListener(OnClickCb);
	}

	public void SetSelect(bool _1)
	{
		IsSelect = _1;
		CommonUIStateController itemCtrl = m_itemCtrl;
		string text;
		if (_1)
		{
			text = "Selected";
		}
		else
		{
			text = (IsUnLock ? "Normal" : "Gray");
		}
		itemCtrl.SetToUIStateExtra(text);
	}

	private void ShowInternal()
	{
		m_itemCtrl.SetToUIStateExtra(IsUnLock ? "Normal" : "Gray");
		m_repeat.SetActiveSafely(GreenSnakeUtils.IsSectionNodeHasRepeat(ConfSeaInfo) && IsComplete);
	}

	private void OnClickCb()
	{
		if (EventOnClickCb != null)
		{
			EventOnClickCb(this);
		}
	}
}
