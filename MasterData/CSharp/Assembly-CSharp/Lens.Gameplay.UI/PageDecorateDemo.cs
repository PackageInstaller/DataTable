using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("pageDecorateDemo")]
public class PageDecorateDemo : Page
{
	public class DecoItem : UIModule
	{
		private int m_idx = -1;

		private Action<int> m_cb;

		public override void Created()
		{
		}

		public override void OnOpen()
		{
			bind.GetComponent<LButton>("Btn").onClick.AddListener(OnBtnClick);
		}

		public override void OnClose()
		{
			bind.GetComponent<LButton>("Btn").onClick.RemoveListener(OnBtnClick);
		}

		private void OnBtnClick()
		{
			m_cb?.Invoke(m_idx);
		}

		public void Init(int index, Action<int> func)
		{
			m_idx = index;
			m_cb = func;
		}

		public void SetText(string text)
		{
			bind.GetComponent<LTextMeshProUGUI>("text").text = text;
		}
	}

	private ModelControl m_modelCtrl;

	private BiologyAvatar m_biologyData;

	private List<string> m_decoList = new List<string>();

	private Dictionary<string, string> m_decoDict = new Dictionary<string, string>();

	private bool isHead;

	private bool isBreast;

	private bool isBack;

	private const string HeadFold = "Character/Replacement/HeadWear/";

	private const string BreastFold = "Character/Replacement/ChestWear/";

	private const string BackFold = "Character/Replacement/BackWear/";

	private TableComponent<DecoItem> m_decoItemList;

	public override void Created()
	{
		bind.GetComponent<LButton>("btn_close").onClick.AddListener(OnClickClose);
		bind.GetComponent<LToggle>("toggle_head").onValueChanged.AddListener(OnToggleHead);
		bind.GetComponent<LToggle>("toggle_breast").onValueChanged.AddListener(OnToggleBreast);
		bind.GetComponent<LToggle>("toggle_back").onValueChanged.AddListener(OnToggleBack);
		bind.GetComponent<LButton>("btn_add").onClick.AddListener(OnClickAdd);
		bind.GetComponent<LList>("content").onAddHandler = OnListAddHandler;
		m_decoItemList = AddComponent<TableComponent<DecoItem>>();
		HeroEntity entity = AzurWorld.playerMgr.myPlayerData.GetHeroEntity().GetEntity<HeroEntity>();
		m_modelCtrl = entity.model.gameObject.GetComponent<ModelControl>();
		m_biologyData = m_modelCtrl.transform.GetChild(0).GetComponent<BiologyAvatar>();
		m_biologyData.isSync = true;
		AvatarData defaultData = AzurWorld.avatarMgr.GetDefaultData(2);
		AzurWorld.avatarMgr.SetAvatar(m_modelCtrl, defaultData, entity.data.configId);
	}

	private void OnClickClose()
	{
		UIManager.Close("pageDecorateDemo");
	}

	private void OnClickAdd()
	{
		ClothesData clothesData = ClassManager.Get<ClothesData>();
		clothesData.prefabPath = bind.GetComponent<LInputField>("input").text;
		clothesData.regionName = ClothesControl.EClothesRegion.Head;
		clothesData.regionPath = "Head";
		float x = (float.TryParse(bind.GetComponent<LInputField>("scaleX").text, out var result) ? result : 1f);
		float y = (float.TryParse(bind.GetComponent<LInputField>("scaleY").text, out var result2) ? result2 : 1f);
		float z = (float.TryParse(bind.GetComponent<LInputField>("scaleZ").text, out var result3) ? result3 : 1f);
		float x2 = (float.TryParse(bind.GetComponent<LInputField>("posX").text, out var result4) ? result4 : 0f);
		float y2 = (float.TryParse(bind.GetComponent<LInputField>("posY").text, out var result5) ? result5 : 0f);
		float z2 = (float.TryParse(bind.GetComponent<LInputField>("posZ").text, out var result6) ? result6 : 0f);
		float x3 = (float.TryParse(bind.GetComponent<LInputField>("rotX").text, out var result7) ? result7 : 0f);
		float y3 = (float.TryParse(bind.GetComponent<LInputField>("rotY").text, out var result8) ? result8 : 0f);
		float z3 = (float.TryParse(bind.GetComponent<LInputField>("rotZ").text, out var result9) ? result9 : 0f);
		clothesData.scale = new Vector3(x, y, z);
		clothesData.posOffset = new Vector3(x2, y2, z2);
		clothesData.rotOffset = new Vector3(x3, y3, z3);
		m_biologyData.decorateControlModel.AddClothes(clothesData);
	}

	private void OnToggleHead(bool isOn)
	{
		isHead = isOn;
		OnToggle();
	}

	private void OnToggleBreast(bool isOn)
	{
		isBreast = isOn;
		OnToggle();
	}

	private void OnToggleBack(bool isOn)
	{
		isBack = isOn;
		OnToggle();
	}

	private void OnToggle()
	{
		m_decoList.Clear();
		m_decoDict.Clear();
		_ = isHead;
		_ = isBreast;
		_ = isBack;
		LList component = bind.GetComponent<LList>("content");
		component.totalCount = m_decoList.Count;
		component.ReloadData();
	}

	private void OnListAddHandler(GameObject go, int index, bool isAnim)
	{
		DecoItem decoItem = m_decoItemList.Spawn(go, index);
		decoItem.Init(index, OnClickCb);
		decoItem.SetText(m_decoDict.get_Item(m_decoList.get_Item(index)));
	}

	private void OnClickCb(int idx)
	{
		bind.GetComponent<LInputField>("input").text = m_decoList.get_Item(idx);
	}
}
