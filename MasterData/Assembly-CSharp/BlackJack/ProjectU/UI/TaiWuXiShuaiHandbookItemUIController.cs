using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

internal sealed class TaiWuXiShuaiHandbookItemUIController : ScrollItemBaseUIController
{
	public Action<TaiWuXiShuaiHandbookDisplayItem, GameObject> ActionOnClick;

	private TaiWuXiShuaiHandbookDisplayItem m_item;

	private TaiWuXiShuaiCricketItemUIController m_cricketItemCtrl;

	[AutoBind("./NameGroup/Text", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_nameText;

	[AutoBind("./SelectImage", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_selectImage;

	public void UpdateView(int _1, TaiWuXiShuaiHandbookDisplayItem _1, bool _1)
	{
		m_item = _1;
		TaiWuXiShuaiCricketInfo taiWuXiShuaiCricketInfo = TaiWuXiShuaiViewDataUtility.BuildHandbookDisplayCricketInfo(_1);
		bool flag = _1?.TryGetRuntimeHandbookInfo(_1, out var _) ?? false;
		if (m_cricketItemCtrl != null)
		{
			m_cricketItemCtrl.Refresh(taiWuXiShuaiCricketInfo);
			m_cricketItemCtrl.SetInteractable(_1 != null);
			SetColor((taiWuXiShuaiCricketInfo != null && !flag) ? new Color(0.32f, 0.32f, 0.32f) : Color.white);
		}
		if (m_nameText != null)
		{
			m_nameText.text = ((_1 == null) ? string.Empty : _1.GetName());
		}
		if (m_selectImage != null)
		{
			m_selectImage.SetActiveSafely(_1);
		}
	}

	public override void Clear()
	{
		if (m_cricketItemCtrl != null)
		{
			m_cricketItemCtrl.ActionOnClick = null;
			m_cricketItemCtrl.Clear();
		}
		ActionOnClick = null;
		m_item = null;
		base.Clear();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_cricketItemCtrl = GameObjectUtility.AddControllerToGameObject<TaiWuXiShuaiCricketItemUIController>(gameObject);
		if (m_cricketItemCtrl != null)
		{
			m_cricketItemCtrl.ActionOnClick = OnCricketClick;
		}
	}

	private void OnCricketClick(TaiWuXiShuaiCricketInfo _1, GameObject _1)
	{
		if (m_item != null)
		{
			ActionOnClick?.Invoke(m_item, _1);
		}
	}

	private void SetColor(Color _1)
	{
		m_cricketItemCtrl?.SetSpineColor(_1);
	}
}
