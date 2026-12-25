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

	public void UpdateView(int p1, TaiWuXiShuaiHandbookDisplayItem p2, bool p3)
	{
		m_item = p2;
		TaiWuXiShuaiCricketInfo taiWuXiShuaiCricketInfo = TaiWuXiShuaiViewDataUtility.BuildHandbookDisplayCricketInfo(p2);
		bool flag = p2?.TryGetRuntimeHandbookInfo(p1, out var _) ?? false;
		if (m_cricketItemCtrl != null)
		{
			m_cricketItemCtrl.Refresh(taiWuXiShuaiCricketInfo);
			m_cricketItemCtrl.SetInteractable(p2 != null);
			SetColor((taiWuXiShuaiCricketInfo != null && !flag) ? new Color(0.32f, 0.32f, 0.32f) : Color.white);
		}
		if (m_nameText != null)
		{
			m_nameText.text = ((p2 == null) ? string.Empty : p2.GetName());
		}
		if (m_selectImage != null)
		{
			m_selectImage.SetActiveSafely(p3);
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

	private void OnCricketClick(TaiWuXiShuaiCricketInfo p1, GameObject p2)
	{
		if (m_item != null)
		{
			ActionOnClick?.Invoke(m_item, p2);
		}
	}

	private void SetColor(Color p1)
	{
		m_cricketItemCtrl?.SetSpineColor(p1);
	}
}
