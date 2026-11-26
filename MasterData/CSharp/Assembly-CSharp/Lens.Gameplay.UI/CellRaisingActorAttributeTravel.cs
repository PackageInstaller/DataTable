using DG.Tweening;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellRaisingActorAttributeTravel : CellRaisingActorAttribute
{
	protected const string TXT_TRAIN = "txt_train";

	protected const string ACTIVE_ADD = "active_add";

	protected const string VX_SELECTION_FILLED = "vx_selection_filled";

	protected const string GO_PROGRESS_2 = "go_progress2";

	protected const string FILL_PROGRESS_2 = "fill_progress2";

	protected LTextMeshProUGUIBinderWrap<string> m_txtTrain;

	protected GameObjectBinderWrapBool m_activeAdd;

	protected GameObjectBinderWrapBool m_vxSelectionFilled;

	protected GameObjectBinderWrapBool m_goProgress2;

	protected LImageBinderWrapFloat m_fillProgress2;

	private Tween m_trainValueTween;

	private Tween m_trainBarTween;

	private Tween m_realAttrAddTween;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtTrain = new LTextMeshProUGUIBinderWrap<string>("txt_train", bind);
		m_activeAdd = new GameObjectBinderWrapBool("active_add", bind);
		m_vxSelectionFilled = new GameObjectBinderWrapBool("vx_selection_filled", bind);
		if (bind.Get<GameObject>("go_progress2") != null)
		{
			m_goProgress2 = new GameObjectBinderWrapBool("go_progress2", bind);
		}
		if (bind.Get<LImage>("fill_progress2") != null)
		{
			m_fillProgress2 = new LImageBinderWrapFloat("fill_progress2", bind);
		}
	}

	public override void OnClose()
	{
		StopAddValueTweens();
		base.OnClose();
	}

	protected override void OnAttrChange()
	{
		int num = AzurWorld.scenarioManager.RuntimeData.UseAttrChange(GrowupAttrChangeType.GrowupAttrChangeEvent, AttributeID);
		if (num > 0)
		{
			SetAddValue(num);
		}
		num = AzurWorld.scenarioManager.RuntimeData.UseAttrChange(GrowupAttrChangeType.GrowupAttrChangeShop, AttributeID);
		if (num > 0)
		{
			SetAddValue(num);
		}
	}

	public override void SetAttribute(int attrId)
	{
		StopAddValueTweens();
		base.SetAttribute(attrId);
	}

	public override void SetAddValue(int value)
	{
		StopAddValueTweens();
		if (value <= 0)
		{
			base.SetAddValue(value);
			m_activeAdd.Value = false;
			m_vxSelectionFilled.Value = false;
			return;
		}
		int endValue = GetCurrentAttributeValue();
		int startValue = endValue - value;
		GetAttrFillInfo(startValue, out var startLevel, out var startFill, out var rateConfig);
		GetAttrFillInfo(endValue, out var endLevel, out var endFill, out rateConfig);
		m_txtTrain.Value = "+" + value;
		m_activeAdd.Value = false;
		m_activeAdd.Value = true;
		UpdatePreviewFill((startLevel == endLevel) ? endFill : 0.88f);
		Sequence sequence = DOTween.Sequence();
		sequence.AppendInterval(0.8f);
		sequence.AppendCallback(() =>
		{
			RefreshShow();
			m_activeAdd.Value = false;
			PlayResultProgress(startLevel, startFill, endLevel, endFill);
			bool flag = AzurWorld.scenarioManager.RuntimeData.GetAttrRankData(endValue).rating > AzurWorld.scenarioManager.RuntimeData.GetAttrRankData(startValue).rating;
			PlayAnimation(flag ? "anim_cellpaisingactorattribute_levelup" : "anim_cellpaisingactorattribute_up");
		});
		m_realAttrAddTween = sequence;
	}

	protected override void OnLevelChanged(int previousLevel, int currentLevel)
	{
		if (previousLevel < currentLevel)
		{
			m_vxSelectionFilled.Value = false;
			m_vxSelectionFilled.Value = true;
		}
	}

	private void PlayResultProgress(int startLevel, float startFill, int endLevel, float endFill)
	{
		UpdateFillWhite(startFill);
		if (startLevel == endLevel)
		{
			UpdatePreviewFill(Mathf.Clamp(endFill, 0f, 0.88f));
			m_trainBarTween = DOTween.To(() => startFill, UpdateFillWhite, endFill, 0.5f).SetEase(Ease.OutQuad).OnComplete(HidePreviewFill);
			return;
		}
		Sequence sequence = DOTween.Sequence();
		int num = startLevel;
		float num2 = startFill;
		UpdatePreviewFill(0.88f);
		while (num < endLevel)
		{
			float from = num2;
			sequence.Append(DOTween.To(() => from, UpdateFillWhite, 0.88f, 0.3f).SetEase(Ease.OutQuad));
			int nextLevel = num + 1;
			_ = nextLevel;
			sequence.AppendCallback(() =>
			{
				UpdateFillWhite(0.12f);
				UpdateLevelIcon(nextLevel);
			});
			num = nextLevel;
			num2 = 0.12f;
		}
		float finalFrom = num2;
		UpdatePreviewFill(Mathf.Clamp(endFill, 0f, 0.88f));
		sequence.Append(DOTween.To(() => finalFrom, UpdateFillWhite, endFill, 0.3f).SetEase(Ease.OutQuad).OnComplete(HidePreviewFill));
		m_trainBarTween = sequence;
	}

	private void StopAddValueTweens()
	{
		m_trainValueTween?.Kill();
		m_trainValueTween = null;
		m_trainBarTween?.Kill();
		m_trainBarTween = null;
		m_realAttrAddTween?.Kill();
		m_realAttrAddTween = null;
		HidePreviewFill();
	}

	protected virtual void UpdatePreviewFill(float newFill)
	{
		if (m_goProgress2.bindData.obj != null)
		{
			m_goProgress2.Value = true;
		}
		if (m_fillProgress2.bindData.obj != null)
		{
			m_fillProgress2.Value = newFill;
		}
	}

	protected virtual void HidePreviewFill()
	{
		if (m_goProgress2.bindData.obj != null)
		{
			m_goProgress2.Value = false;
		}
	}
}
