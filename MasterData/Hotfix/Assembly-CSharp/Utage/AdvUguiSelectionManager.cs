using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace Utage;

[AddComponentMenu("Utage/ADV/AdvUguiSelectionManager")]
public class AdvUguiSelectionManager : MonoBehaviour
{
	protected enum SelectedColorMode
	{
		None,
		Change
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass26_0
	{
		public AdvSelection selectionData;

		public _003C_003Ec__DisplayClass26_0()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal bool _003CGetPrefab_003Eb__0(GameObject x)
		{
			return x.name == selectionData.PrefabName;
		}
	}

	[SerializeField]
	protected AdvEngine engine;

	[SerializeField]
	protected SelectedColorMode selectedColorMode;

	[SerializeField]
	protected Color selectedColor = new Color(0.8f, 0.8f, 0.8f);

	[SerializeField]
	protected List<GameObject> prefabList;

	private LayoutGroup listView;

	private CanvasGroup canvasGroup;

	private List<GameObject> items = new List<GameObject>();

	private Transform rootTrans;

	public AdvEngine Engine => LHNGKALMHLN.MCJFCCOOKJM(this, ref engine);

	protected List<GameObject> PrefabList => prefabList;

	protected AdvSelectionManager SelectionManager => engine.SelectionManager;

	public LayoutGroup ListView => LHNGKALMHLN.FGHENAKNPKN(this, ref listView);

	private CanvasGroup CanvasGroup => LHNGKALMHLN.EDMFCKNEDOJ(gameObject, ref canvasGroup);

	public List<GameObject> Items => items;

	public virtual void Open()
	{
		gameObject.SetActive(value: true);
	}

	public unsafe virtual void Close()
	{
		//IL_0009: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((sbyte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (sbyte)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0008: Stack underflow*/ = /*Error near IL_0008: Stack underflow*/;
		if ((int)/*Error near IL_000b: Stack underflow*/ <= (int)((short[])/*Error near IL_0009: Stack underflow*/)[/*Error near IL_0009: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ <= /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	protected virtual void Awake()
	{
		rootTrans = transform.Find("Root");
		SelectionManager.OnClear.AddListener(OnClear);
		SelectionManager.OnBeginShow.AddListener(OnBeginShow);
		SelectionManager.OnBeginWaitInput.AddListener(OnBeginWaitInput);
		ClearAll();
	}

	protected virtual void ClearAll()
	{
		foreach (GameObject item in Items)
		{
			Object.Destroy(item);
		}
		Items.Clear();
		rootTrans.gameObject.SetActive(value: false);
	}

	protected virtual void CreateItems()
	{
		ClearAll();
		List<GameObject> list = new List<GameObject>();
		foreach (AdvSelection selection in SelectionManager.Selections)
		{
			GameObject gameObject = Object.Instantiate(GetPrefab(selection), ListView.transform);
			AdvUguiSelection componentInChildren = gameObject.GetComponentInChildren<AdvUguiSelection>();
			if ((bool)componentInChildren)
			{
				componentInChildren.Init(selection, OnTap);
			}
			SelectedColorMode selectedColorMode = this.selectedColorMode;
			if (selectedColorMode != SelectedColorMode.None && selectedColorMode == SelectedColorMode.Change && Engine.SystemSaveData.SelectionData.Check(selection))
			{
				gameObject.SendMessage("OnInitSelected", selectedColor);
			}
			Items.Add(gameObject);
			if (!selection.X.HasValue || !selection.Y.HasValue)
			{
				list.Add(gameObject);
			}
			else
			{
				LHNGKALMHLN.LNILLCFJMOJ(transform, gameObject, new Vector3(selection.X.Value, selection.Y.Value, 0f));
			}
		}
	}

	protected virtual GameObject GetPrefab(AdvSelection selectionData)
	{
		_003C_003Ec__DisplayClass26_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass26_0();
		CS_0024_003C_003E8__locals4.selectionData = selectionData;
		GameObject gameObject = null;
		if (!string.IsNullOrEmpty(CS_0024_003C_003E8__locals4.selectionData.PrefabName))
		{
			gameObject = PrefabList.Find((GameObject x) => x.name == CS_0024_003C_003E8__locals4.selectionData.PrefabName);
			if (gameObject != null)
			{
				return gameObject;
			}
			Debug.LogError("Not found Selection Prefab : " + CS_0024_003C_003E8__locals4.selectionData.PrefabName);
		}
		return (PrefabList.Count > 0) ? PrefabList.get_Item(0) : null;
	}

	protected virtual void CallbackCreateItem(GameObject go, int index)
	{
		AdvSelection data = SelectionManager.Selections.get_Item(index);
		go.GetComponentInChildren<AdvUguiSelection>().Init(data, OnTap);
	}

	protected virtual void OnTap(AdvUguiSelection item)
	{
		SelectionManager.Select(item.Data);
		engine.BacklogManager.AddSelection(item.Data.Text);
		ClearAll();
	}

	public virtual void OnClear(AdvSelectionManager manager)
	{
		ClearAll();
	}

	public virtual void OnBeginShow(AdvSelectionManager manager)
	{
		CreateItems();
		CanvasGroup.interactable = false;
		rootTrans.gameObject.SetActive(value: true);
	}

	public virtual void OnBeginWaitInput(AdvSelectionManager manager)
	{
		CanvasGroup.interactable = true;
	}
}
