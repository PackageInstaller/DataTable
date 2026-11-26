using Lens.Framework.UI;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class ModuleTaskSubmitReference : MonoBehaviour
{
	[field: Header("Bind Modules")]
	[field: SerializeField]
	public GameObject moduleFormationPetProperty { get; private set; }

	[field: SerializeField]
	public GameObject moduleBagTip { get; private set; }

	[field: Header("Bind Field")]
	[field: SerializeField]
	public GameObject emptyObj { get; private set; }

	[field: SerializeField]
	public LTextMeshProUGUI txtTitle { get; private set; }

	[field: SerializeField]
	public LTextMeshProUGUI txtDesc { get; private set; }

	[field: SerializeField]
	public GameObject txtConditionObj { get; private set; }

	[field: SerializeField]
	public LTextMeshProUGUI txtConditionDesc { get; private set; }

	[field: SerializeField]
	public GameObject submitBg { get; private set; }

	[field: SerializeField]
	public Transform itemBagsRoot { get; private set; }

	[field: SerializeField]
	public Transform itemSubmitRoot { get; private set; }

	[field: SerializeField]
	public GameObject itemBagListObj { get; private set; }

	[field: SerializeField]
	public LList itemBagList { get; private set; }

	[field: SerializeField]
	public LList petBagList { get; private set; }

	[field: SerializeField]
	public LList itemSubmitList { get; private set; }

	[field: SerializeField]
	public LList petSubmitList { get; private set; }

	[field: SerializeField]
	public LToggle btnsToogle { get; private set; }

	[field: SerializeField]
	public GameObject bottomListContentBg { get; private set; }

	[field: SerializeField]
	public GameObject itemSubmitObj { get; private set; }

	[field: SerializeField]
	public GameObject petSubmitObj { get; private set; }

	[field: SerializeField]
	public GameObject itemBagObj { get; private set; }

	[field: SerializeField]
	public GameObject petBagObj { get; private set; }

	[field: Header("Bind Method")]
	[field: SerializeField]
	public LButton fastSelectButton { get; private set; }

	[field: SerializeField]
	public LButton submitButton { get; private set; }

	[field: SerializeField]
	public LButton submitButton_Large { get; private set; }

	[field: SerializeField]
	public LButton bgButton { get; private set; }

	[field: Header("Bind Prefab")]
	[field: SerializeField]
	public GameObject subItemPrefab { get; private set; }

	[field: SerializeField]
	public GameObject bagItemPrefab { get; private set; }

	[field: SerializeField]
	public GameObject kiboItemPrefab { get; private set; }
}
