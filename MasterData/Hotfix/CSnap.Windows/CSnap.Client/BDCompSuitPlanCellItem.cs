using CSnap.Gameplay;

namespace CSnap.Client;

public class BDCompSuitPlanCellItem : TabBtnSelectLoopCell
{
	public MonoBDCompSuitPlanCellItem _monoData;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoBDCompSuitPlanCellItem>();
		}
	}

	public override void RefreshTitle(string titleTxt)
	{
		_monoData.txtNormal.SetText(titleTxt);
		_monoData.txtOn.SetText(titleTxt);
	}

	public override void RefreshByCustom(CommonTabData data, int index)
	{
		_monoData.txtOnNum.SetText(IntToStringCache.ToStringCached(index + 1));
		_monoData.txtNum.SetText(IntToStringCache.ToStringCached(index + 1));
	}
}
