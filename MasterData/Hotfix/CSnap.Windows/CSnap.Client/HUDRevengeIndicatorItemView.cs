namespace CSnap.Client;

public class HUDRevengeIndicatorItemView : HUDBaseItemView
{
	private const int killerLanguageId = 13500;

	public UITextMeshPro TextMeshPro;

	public override bool IsHudType(EHUDType eType)
	{
		return eType == EHUDType.RevengeIndicator;
	}

	public override void OnCreate(uint ownerEntityId)
	{
		base.OnCreate(ownerEntityId);
		TextMeshPro.text = LocalizationManager.Instance.GetLanguage(13500uL);
		canvasGroup.alpha = 0f;
	}

	public override void Recycle()
	{
		base.Recycle();
		canvasGroup.alpha = 0f;
	}

	public void ShowAIHud(uint matchEntityId)
	{
		if (CacheOwnerEntityId == matchEntityId)
		{
			canvasGroup.alpha = 1f;
		}
		else
		{
			canvasGroup.alpha = 0f;
		}
	}

	public void HideAIHud(uint matchEntityId)
	{
		if (CacheOwnerEntityId == matchEntityId)
		{
			canvasGroup.alpha = 0f;
		}
	}

	public override void SetAlpha(float fValue)
	{
	}

	public override void SetActive(bool bValue)
	{
	}
}
