using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleRogueCarpInfo : UIModule
{
	private const string TXT_NAME = "txtName";

	private const string IMG_ELEMENT = "imgElement";

	private const string TXT_ELEMENT = "txtElement";

	private const string CELL_ROGUE_CARP = "cellRogueCarp";

	private const string TXT_DESCRIPTION_NOW = "txtDescriptionNow";

	private const string TXT_DESCRIPTION_NEXT = "txtDescriptionNext";

	private const string TOGGLE_DESC = "toggleDesc";

	private const string LAB_DESCRIPTION_NEXT = "labDescriptionNext";

	public LTextMeshProUGUI m_txtName;

	public LImage m_imgElement;

	public LTextMeshProUGUI m_txtElement;

	public CellRogueCarp m_cellRogueCarp;

	public LTextMeshProUGUI m_txtDescriptionNow;

	public LTextMeshProUGUI m_txtDescriptionNext;

	public LToggle m_toggleDesc;

	public LTextMeshProUGUI m_labDescriptionNext;

	public int id { get; private set; }

	public override void Created()
	{
		m_txtName = bind.GetComponent<LTextMeshProUGUI>("txtName");
		m_imgElement = bind.GetComponent<LImage>("imgElement");
		m_txtElement = bind.GetComponent<LTextMeshProUGUI>("txtElement");
		m_cellRogueCarp = AddModule<CellRogueCarp, GameObject>(this, bind.GetComponent<UIBinding>("cellRogueCarp").gameObject);
		m_txtDescriptionNow = bind.GetComponent<LTextMeshProUGUI>("txtDescriptionNow");
		m_txtDescriptionNext = bind.GetComponent<LTextMeshProUGUI>("txtDescriptionNext");
		m_toggleDesc = bind.GetComponent<LToggle>("toggleDesc");
		m_labDescriptionNext = bind.GetComponent<LTextMeshProUGUI>("labDescriptionNext");
		m_toggleDesc.onValueChanged.AddListener(OnClickToggle);
	}

	public override void Destroy()
	{
		base.Destroy();
		m_toggleDesc.onValueChanged.RemoveAllListeners();
	}

	private void Refresh()
	{
		TDRogueCarp data = TDBaseTable<TDRogueCarpTable, TDRogueCarp, int>.GetData(id);
		if (data != null)
		{
			m_txtName.text = data.name.value;
			m_txtDescriptionNow.text = (m_toggleDesc.isOn ? data.simpleDesc.value : data.fullDesc.value);
			TDRogueCarptype data2 = TDBaseTable<TDRogueCarptypeTable, TDRogueCarptype, int>.GetData(data.type);
			if (data2 != null)
			{
				m_imgElement.LoadSprite(data2.littleicon[0]);
			}
			TDRogueCarp data3 = TDBaseTable<TDRogueCarpTable, TDRogueCarp, int>.GetData(data.levelupID);
			if (data3 != null)
			{
				m_labDescriptionNext.gameObject.SetActive(value: true);
				m_txtDescriptionNext.gameObject.SetActive(value: true);
				m_txtDescriptionNext.text = (m_toggleDesc.isOn ? data3.simpleDesc.value : data3.fullDesc.value);
			}
			else
			{
				m_labDescriptionNext.gameObject.SetActive(value: false);
				m_txtDescriptionNext.gameObject.SetActive(value: false);
			}
			m_cellRogueCarp.SetCarpID(id);
		}
	}

	private void OnClickToggle(bool value)
	{
		Refresh();
	}

	public void SetCarpID(int id)
	{
		this.id = id;
		Refresh();
	}
}
