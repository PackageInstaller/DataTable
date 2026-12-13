using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guide;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuideGMItemUIController : UIControllerBase
{
	public enum EState
	{
		Normal,
		Running,
		Lock,
		Complete
	}

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_btn;

	[AutoBind("./Highlight", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_highlight;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nameText;

	[AutoBind("./IdText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_idText;

	[AutoBind("./State/StateText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_stateText;

	public Action<GuideGMItemUIController> actionOnClicked;

	private GuideGroupInfo m_groupInfo;

	private GuideStepInfo m_stepInfo;

	private EState m_state;

	public EState state => m_state;

	public GuideGroupInfo groupInfo => m_groupInfo;

	public GuideStepInfo stepInfo => m_stepInfo;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.onClick.AddListener(OnClicked);
	}

	private void OnClicked()
	{
		if (actionOnClicked != null)
		{
			actionOnClicked(this);
		}
	}

	public void SetInfo(GuideGroupInfo _1)
	{
		m_groupInfo = _1;
		m_stepInfo = null;
		m_idText.text = _1.id.ToString();
		m_nameText.text = _1.descStr;
		m_state = GetState(_1);
		switch (state)
		{
		case EState.Normal:
		{
			string text4 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Unfinished);
			m_stateText.text = text4;
			break;
		}
		case EState.Lock:
		{
			string text3 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_NotUnlocked);
			m_stateText.text = text3;
			break;
		}
		case EState.Complete:
		{
			string text2 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_AlreadyFinished);
			m_stateText.text = text2;
			break;
		}
		case EState.Running:
		{
			string text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Executing);
			m_stateText.text = text;
			break;
		}
		}
	}

	public void SetInfo(GuideStepInfo _1)
	{
		m_groupInfo = null;
		m_stepInfo = _1;
		m_idText.text = _1.id.ToString();
		m_nameText.text = ConfigDataUtils._0024kGb(_1.config.DescStrKey);
		m_state = GetState(_1);
		switch (state)
		{
		case EState.Normal:
		{
			string text4 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Unfinished);
			m_stateText.text = text4;
			break;
		}
		case EState.Lock:
		{
			string text3 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_NotUnlocked);
			m_stateText.text = text3;
			break;
		}
		case EState.Complete:
		{
			string text2 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_AlreadyFinished);
			m_stateText.text = text2;
			break;
		}
		case EState.Running:
		{
			string text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Executing);
			m_stateText.text = text;
			break;
		}
		}
	}

	public void SetHighlight(bool _1)
	{
		m_highlight.SetActiveSafely(_1);
	}

	private EState GetState(GuideGroupInfo _1)
	{
		if (Singleton<GuideManager>.Instance.CheckStepGroupRunning(_1.id))
		{
			return EState.Running;
		}
		if (Singleton<GuideManager>.Instance.CheckStepGroupComplete(_1.id, _1: false))
		{
			return EState.Complete;
		}
		if (!_1.enabled)
		{
			return EState.Lock;
		}
		return EState.Normal;
	}

	private EState GetState(GuideStepInfo _1)
	{
		return Singleton<GuideManager>.Instance.GetStepState(_1.id) switch
		{
			-1 => EState.Complete, 
			0 => EState.Running, 
			1 => EState.Normal, 
			_ => EState.Normal, 
		};
	}
}
