using CSnap.UIFramework;

namespace CSnap.Client;

public class LotteryPuchaButton : AUIItemView
{
	private MonoLotteryPuchaButton monoData;

	public void SetUILanguage(int languageId, bool isShow = true)
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoLotteryPuchaButton>();
		}
		monoData.txtEnter.SetTBText(languageId);
		UIUtils.SetActive(monoData.priceObj, isShow);
	}

	public void SetUIIcon(int iconId)
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoLotteryPuchaButton>();
		}
		UIUtils.SetImage(PbConfigManager.GetTables().TbItemsBase.Get(iconId).Icon, monoData.imgConsumeIcon);
	}

	public void SetPuchaData(string cost, int discount)
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoLotteryPuchaButton>();
		}
		monoData.txtNumber.SetText(cost);
		monoData.txtDiscount.gameObject.SetActive(discount > 0);
		monoData.txtDiscount.SetText(discount.ToString());
	}

	public void SetText(string str)
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoLotteryPuchaButton>();
		}
		monoData.txtNumber.SetText(str);
		monoData.txtDiscount.gameObject.SetActive(value: false);
	}
}
