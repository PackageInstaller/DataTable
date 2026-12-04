using Entitas;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class UTCAChargeTextOperator : IUTCAMonoOperator<UTCAChargeParam>, IUTCAMonoOperatorBase, IResetable, IUTCARequestData
{
	public UITextMeshPro chargetext;

	public Animation animOnChargeFull;

	public Image[] SliderImage;

	public CanvasGroup root;

	public CanvasGroup animCg;

	public CanvasGroup rootTxt;

	public Material ChargeRing;

	public CanvasGroup ChargeRingCg;

	private UTCAWeaponBaseDataCollection _collection;

	private UTCARoleDataCollection _roleCollection;

	private bool bChargeFull;

	public void RequestProgressDataCollection(UTCAController controller)
	{
		_collection = controller.RequestProgressDataCollection<UTCAWeaponBaseDataCollection>();
		_roleCollection = controller.RequestProgressDataCollection<UTCARoleDataCollection>();
	}

	public void Init()
	{
	}

	public void OperateMono(UTCAChargeParam param)
	{
		if (param.IsShow)
		{
			if (root != null)
			{
				root.alpha = 1f;
			}
			if (rootTxt != null)
			{
				rootTxt.alpha = 1f;
			}
			if (param.IsPause && animCg != null)
			{
				animCg.alpha = 0f;
			}
			float num = 0f;
			if (param.MaxValue > 0f)
			{
				num = Mathf.Clamp01(Mathf.InverseLerp(param.MinValue, param.MaxValue, param.Value));
			}
			if (SliderImage != null)
			{
				Image[] sliderImage = SliderImage;
				foreach (Image image in sliderImage)
				{
					if (image != null)
					{
						image.fillAmount = num;
					}
				}
			}
			if (ChargeRing != null)
			{
				ChargeRing.SetFloat("_Radius", 1f - num);
			}
			if (ChargeRingCg != null)
			{
				if (num > 0f)
				{
					ChargeRingCg.alpha = 1f;
				}
				else
				{
					ChargeRingCg.alpha = 0f;
				}
			}
			if (chargetext != null)
			{
				chargetext.text = $"{(int)(num * 100f)}%";
			}
			if (!bChargeFull && num >= 1f)
			{
				bChargeFull = true;
				if (animCg != null)
				{
					animCg.alpha = 1f;
				}
				animOnChargeFull?.Play();
			}
			if (bChargeFull && num < 1f)
			{
				if (animCg != null)
				{
					animCg.alpha = 0f;
				}
				bChargeFull = false;
			}
		}
		else
		{
			if (root != null)
			{
				root.alpha = 0f;
			}
			if (rootTxt != null)
			{
				rootTxt.alpha = 0f;
			}
		}
	}

	public void Dispose()
	{
		Reset();
	}

	public void Reset()
	{
		bChargeFull = false;
	}
}
