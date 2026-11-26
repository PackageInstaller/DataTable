using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.UI.Shop;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ShopPetStageItem : UIModule
{
	private const string ACTIVE_CHOOSE = "active_choose";

	private const string IMG_PET = "img_pet";

	private const string IMG_STAGE = "img_stage";

	private const string TXT_STAGE = "txt_stage";

	private const string ON_BTN_CLICK = "on_btn_click";

	private const string ACTIVE_CHOSEN = "active_chosen";

	private GameObjectBinderWrapBool m_activeChoose;

	private LImageBinderWrap<string> m_imgPet;

	private LImageBinderWrap<string> m_imgStage;

	private LTextMeshProUGUIBinderWrap<string> m_txtStage;

	private LButtonBinderWrap<UnityAction> m_onBtnClick;

	private GameObjectBinderWrapBool m_activeChosen;

	private int m_petId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_activeChoose = new GameObjectBinderWrapBool("active_choose", bind);
		m_imgPet = new LImageBinderWrap<string>("img_pet", bind);
		m_imgStage = new LImageBinderWrap<string>("img_stage", bind);
		m_txtStage = new LTextMeshProUGUIBinderWrap<string>("txt_stage", bind);
		m_onBtnClick = new LButtonBinderWrap<UnityAction>("on_btn_click", bind);
		m_activeChosen = new GameObjectBinderWrapBool("active_chosen", bind);
	}

	public override void Created()
	{
		m_activeChosen.Value = false;
		m_onBtnClick.Add = OnCellClick;
		EventAdapter<EShopEvent>.instance.RegisterEvent(EShopEvent.ChangeStage, OnStageCellChanged);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		EventAdapter<EShopEvent>.instance.UnregisterEvent(EShopEvent.ChangeStage, OnStageCellChanged);
	}

	public void InitData(int petId)
	{
		m_petId = petId;
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(petId);
		TDWords data2 = TDWordsTable.GetData($"ui_pet_stage{data.petStage}");
		LTextMeshProUGUI lTextMeshProUGUI = bind.Get<LTextMeshProUGUI>("txt_stage");
		if (lTextMeshProUGUI != null)
		{
			lTextMeshProUGUI.SetLangString(data2.words);
		}
		m_imgPet.Value = data.petIcon[0];
	}

	public void OnCellClick()
	{
		if (!m_activeChosen.Value)
		{
			EventAdapter<EShopEvent>.instance.DispatchEvent(EShopEvent.ChangeStage, VarList.Get().AddInt(m_petId));
		}
	}

	public void OnStageCellChanged(EShopEvent id, VarList args)
	{
		m_activeChosen.Value = args.GetInt(0) == m_petId;
	}

	public void SetStageActive()
	{
		m_activeChosen.Value = true;
	}
}
