using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class ModuleGachaInfoRole : UIModule
{
	protected const string CELL_GACHA_DETAIL_TITLE = "cell_gachaDetailTitle";

	protected const string LIST_INFO_ROLE = "list_infoRole";

	protected const string TXT_CONTENT = "txt_content";

	protected const string GO_CONTENT = "go_content";

	protected UIBindingBinderWrap<CellGachaDetailTitle> m_cellGachaDetailTitle;

	protected LListBinderModuleWrap<CellGachaInfoRole> m_listInfoRole;

	protected LTextMeshProUGUIBinderWrap<string> m_txtContent;

	protected GameObjectBinderWrapBool m_goContent;

	private ProbabilityUpTargetModule data;

	private bool hideSsr;

	private int selectedId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_cellGachaDetailTitle = new UIBindingBinderWrap<CellGachaDetailTitle>("cell_gachaDetailTitle", bind, this);
		m_listInfoRole = new LListBinderModuleWrap<CellGachaInfoRole>("list_infoRole", bind, this);
		m_txtContent = new LTextMeshProUGUIBinderWrap<string>("txt_content", bind);
		m_goContent = new GameObjectBinderWrapBool("go_content", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_cellGachaDetailTitle.Dispose();
		m_listInfoRole.Dispose();
	}

	public override void Created()
	{
		m_listInfoRole.SetOnAddAction(OnAddRole);
	}

	public override void Destroy()
	{
		base.Destroy();
	}

	public void SetData(ProbabilityUpTargetModule data, TDGacha tdGacha, int selectedId)
	{
		this.data = data;
		this.selectedId = selectedId;
		hideSsr = tdGacha.gachaType == 10 && selectedId == 0;
		m_goContent.Value = tdGacha.gachaType == 10;
		int num = 0;
		if (!data.hidden && data.star4 != null && data.star4.objects != null && data.star4.objects.Count > 0)
		{
			num++;
		}
		if (!hideSsr && !data.hidden && data.star5 != null && data.star5.objects != null && data.star5.objects.Count > 0)
		{
			num++;
		}
		m_listInfoRole.Count = num;
		m_txtContent.Value = TDWordsTable.Get("ui_gacha_details_choose_tips", tdGacha.gachaName.value, tdGacha.selfChooseuplist.Count);
	}

	private void OnAddRole(GameObject go, int index, bool isNew, CellGachaInfoRole cell)
	{
		if (!hideSsr && data.star5 != null && data.star5.objects != null && data.star5.objects.Count > 0 && index == 0)
		{
			cell.SetData(data.star5, 5, selectedId);
		}
		else if (data.star4 != null && data.star4.objects != null && data.star4.objects.Count > 0)
		{
			cell.SetData(data.star4, 4, selectedId);
		}
	}
}
