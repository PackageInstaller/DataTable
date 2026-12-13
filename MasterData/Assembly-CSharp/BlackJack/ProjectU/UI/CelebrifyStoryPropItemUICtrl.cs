using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CelebrifyStoryPropItemUICtrl : UIControllerBase
{
	public int m_val;

	public CelebrifyStoryOriginPropType m_type;

	[AutoBind("./ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valText;

	[AutoBind("./AddButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_addOneBtn;

	[AutoBind("./MaxButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_addTenBtn;

	[AutoBind("./ReduceButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_subOneBtn;

	[AutoBind("./AddButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_addOneState;

	[AutoBind("./MaxButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_addTenState;

	[AutoBind("./ReduceButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_subOneState;

	public event Action<CelebrifyStoryOriginPropType> EventOnAddOneBtnClick;

	public event Action<CelebrifyStoryOriginPropType> EventOnAddTenBtnClick;

	public event Action<CelebrifyStoryOriginPropType> EventOnSubOneBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void Init(int _1)
	{
		m_type = (CelebrifyStoryOriginPropType)_1;
		m_val = 0;
		m_valText.SetTextSafely(0);
		m_addOneBtn.onClick.AddListener(OnAddOneBtnClick);
		m_addTenBtn.onClick.AddListener(OnAddTenBtnClick);
		m_subOneBtn.onClick.AddListener(OnSubOneBtnClick);
		SetButtonLongPressingListener("m_addOneBtn", delegate
		{
			OnAddOneBtnClick();
		});
		SetButtonLongPressingListener("m_addTenBtn", delegate
		{
			OnAddTenBtnClick();
		});
		SetButtonLongPressingListener("m_subOneBtn", delegate
		{
			OnSubOneBtnClick();
		});
	}

	public void UpdatePropVal(int _1)
	{
		m_val = _1;
		m_valText.SetTextSafely(_1);
	}

	public void SetAddOneBtnState(bool _1)
	{
		m_addOneBtn.interactable = _1;
		m_addOneState.SetToUIStateExtra(_1 ? "Normal" : "Grey");
	}

	public void SetAddTenBtnState(bool _1)
	{
		m_addTenBtn.interactable = _1;
		m_addTenState.SetToUIStateExtra(_1 ? "Normal" : "Grey");
	}

	public void SetSubOneBtnState(bool _1)
	{
		m_subOneBtn.interactable = _1;
		m_subOneState.SetToUIStateExtra(_1 ? "Normal" : "Grey");
	}

	private void OnAddOneBtnClick()
	{
		if (EventOnAddOneBtnClick != null)
		{
			EventOnAddOneBtnClick?.Invoke(m_type);
		}
	}

	private void OnAddTenBtnClick()
	{
		if (EventOnAddTenBtnClick != null)
		{
			EventOnAddTenBtnClick?.Invoke(m_type);
		}
	}

	private void OnSubOneBtnClick()
	{
		if (EventOnSubOneBtnClick != null)
		{
			EventOnSubOneBtnClick?.Invoke(m_type);
		}
	}
}
