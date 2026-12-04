using CSnap.Client;
using UnityEngine;

public class BossProgressTemplateItemView : UIListTemplateBase
{
	[SerializeField]
	public uint entityId;

	[SerializeField]
	public CanvasGroup canvasGroup;

	[SerializeField]
	public HUDBaseItemView[] ary_hudItem;

	private HUDHeadHpItemViewBse m_HpHeadView;

	private bool _hpHeadViewValid;

	public void SetActive(bool bValue)
	{
		canvasGroup.alpha = (bValue ? 1 : 0);
		int i = 0;
		for (int num = ary_hudItem.Length; i < num; i++)
		{
			ary_hudItem[i].SetActive(bValue);
		}
		FreshActiveState();
	}

	public void OnCreate(uint entityId)
	{
		this.entityId = entityId;
		for (int i = 0; i < ary_hudItem.Length; i++)
		{
			HUDBaseItemView hUDBaseItemView = ary_hudItem[i];
			hUDBaseItemView.OnCreate(entityId);
			if (hUDBaseItemView.IsHudType(EHUDType.Hp))
			{
				m_HpHeadView = hUDBaseItemView as HUDHeadHpItemViewBse;
				_hpHeadViewValid = m_HpHeadView != null;
			}
		}
	}

	public void OnRecycle()
	{
		entityId = 0u;
		for (int i = 0; i < ary_hudItem.Length; i++)
		{
			ary_hudItem[i].Recycle();
		}
	}

	public void DoRefresh(float deltaTime)
	{
		for (int i = 0; i < ary_hudItem.Length; i++)
		{
			ary_hudItem[i].DoRefresh(deltaTime);
		}
	}

	private void FreshActiveState()
	{
		float num = canvasGroup.alpha;
		if (!canvasGroup.gameObject.activeSelf)
		{
			num = 0f;
		}
		if (_hpHeadViewValid)
		{
			m_HpHeadView.ParentActive = num - 0.1f > 0f;
		}
	}
}
