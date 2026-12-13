using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CreateLifePropertyUICtrl : UIControllerBase
{
	public Action<int> ActionOnClick;

	private int m_index;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_clickBtn;

	[AutoBind("./SelectImage", AutoBindAttribute.InitState.Inactive, false)]
	private Image m_selectImage;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_clickBtn.OnClick.AddListener(OnBtnClick);
	}

	public void Init(int _1)
	{
		m_index = _1;
	}

	public void UpdateView(int _1)
	{
		m_selectImage.SetActiveSafely(m_index == _1);
	}

	private void OnBtnClick()
	{
		if (ActionOnClick != null)
		{
			ActionOnClick(m_index);
		}
	}
}
