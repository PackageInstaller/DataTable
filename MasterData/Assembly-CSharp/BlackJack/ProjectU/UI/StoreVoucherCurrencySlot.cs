using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class StoreVoucherCurrencySlot : UIControllerBase, IPointerClickHandler, IEventSystemHandler
{
	private bool m_showIfHaveVoucher;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtValue;

	[AutoBind("./AddButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_tipBtn;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_tipBtn.AddClickListener(OnTipBtnClick);
	}

	public void SetShowState(bool _1)
	{
		m_showIfHaveVoucher = _1;
		Refresh();
	}

	public void Refresh()
	{
		int num = GameStaticVar.gamePlayer._0024JED();
		m_txtValue.SetTextSafely(num);
		gameObject.SetActiveSafely(m_showIfHaveVoucher && num > 0);
	}

	public void OnPointerClick(PointerEventData _1)
	{
		MessageBox.Show(StringTableId.StringTableId_VoucherUseTip.GetString().Replace("\\n", "\n"), null, MessageBoxType.Normal, _1: true);
	}

	private void OnTipBtnClick()
	{
		OnPointerClick(null);
	}
}
