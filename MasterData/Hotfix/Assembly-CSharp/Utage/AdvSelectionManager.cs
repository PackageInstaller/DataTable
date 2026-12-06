using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Utage;

[AddComponentMenu("Utage/ADV/Internal/AdvSelectionManager")]
public class AdvSelectionManager : MonoBehaviour, IAdvSaveData, IBinaryIO
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass36_0
	{
		public AdvSelectionManager _003C_003E4__this;

		public AdvSelection select;

		public _003C_003Ec__DisplayClass36_0()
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

		internal void _003CAddSpriteClickEvent_003Eb__0(BaseEventData eventData)
		{
			_003C_003E4__this.OnSpriteClick(eventData, select);
		}
	}

	private AdvEngine engine;

	private List<AdvSelection> selections = new List<AdvSelection>();

	private List<AdvSelection> spriteSelections = new List<AdvSelection>();

	[SerializeField]
	private SelectionEvent onClear = new SelectionEvent();

	[SerializeField]
	private SelectionEvent onBeginShow = new SelectionEvent();

	[SerializeField]
	private SelectionEvent onBeginWaitInput = new SelectionEvent();

	[SerializeField]
	private SelectionEvent onUpdateWaitInput = new SelectionEvent();

	[SerializeField]
	private SelectionEvent onSelected = new SelectionEvent();

	private AdvSelection selected;

	private const int VERSION = 1;

	private const int VERSION_0 = 0;

	public AdvEngine Engine => LHNGKALMHLN.MCJFCCOOKJM(this, ref engine);

	public List<AdvSelection> Selections => selections;

	public List<AdvSelection> SpriteSelections => spriteSelections;

	public bool IsSelected => selected != null;

	public bool IsShowing { get; set; }

	public SelectionEvent OnClear => onClear;

	public SelectionEvent OnBeginShow => onBeginShow;

	public SelectionEvent OnBeginWaitInput => onBeginWaitInput;

	public SelectionEvent OnUpdateWaitInput => onUpdateWaitInput;

	public SelectionEvent OnSelected => onSelected;

	public AdvSelection Selected
	{
		get
		{
			return selected;
		}
		set
		{
			selected = value;
		}
	}

	public bool IsWaitInput { get; set; }

	public int TotalCount => Selections.Count + SpriteSelections.Count;

	public string SaveKey => "AdvSelectionManager";

	public void AddSelection(string label, string text, ExpressionParser exp, string prefabName, float? x, float? y, StringGridRow row)
	{
		selections.Add(new AdvSelection(label, text, exp, prefabName, x, y, row));
	}

	public void AddSelectionClick(string label, string name, bool isPolygon, ExpressionParser exp, StringGridRow row)
	{
		AdvSelection advSelection = new AdvSelection(label, name, isPolygon, exp, row);
		spriteSelections.Add(advSelection);
		AddSpriteClickEvent(advSelection);
	}

	private void AddSpriteClickEvent(AdvSelection select)
	{
		_003C_003Ec__DisplayClass36_0 CS_0024_003C_003E8__locals7 = new _003C_003Ec__DisplayClass36_0();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		CS_0024_003C_003E8__locals7.select = select;
		Engine.GraphicManager.AddClickEvent(CS_0024_003C_003E8__locals7.select.SpriteName, CS_0024_003C_003E8__locals7.select.IsPolygon, CS_0024_003C_003E8__locals7.select.RowData, (BaseEventData eventData) =>
		{
			CS_0024_003C_003E8__locals7._003C_003E4__this.OnSpriteClick(eventData, CS_0024_003C_003E8__locals7.select);
		});
	}

	private void OnSpriteClick(BaseEventData eventData, AdvSelection select)
	{
		if (!(eventData is PointerEventData { pointerId: var pointerId }) || (uint)(pointerId - -1) <= 1u)
		{
			Select(select);
		}
	}

	public void Show()
	{
		selected = null;
		IsShowing = true;
		OnBeginShow.Invoke(this);
	}

	internal bool TryStartWaitInputIfShowing()
	{
		if (selections.Count > 0 || spriteSelections.Count > 0)
		{
			IsWaitInput = true;
			OnBeginWaitInput.Invoke(this);
			return true;
		}
		return false;
	}

	private void Update()
	{
		if (IsWaitInput)
		{
			OnUpdateWaitInput.Invoke(this);
		}
	}

	public virtual void Select(int index)
	{
		Select(selections.get_Item(index));
	}

	public virtual void Select(AdvSelection selected)
	{
		this.selected = selected;
		string jumpLabel = selected.JumpLabel;
		if (selected.Exp != null)
		{
			Engine.Param.CalcExpression(selected.Exp);
		}
		OnSelected.Invoke(this);
		Engine.SystemSaveData.SelectionData.AddData(selected);
		Clear();
		Engine.ScenarioPlayer.MainThread.JumpManager.RegistoreLabel(jumpLabel);
	}

	public void Clear()
	{
		ClearSub();
		OnClear.Invoke(this);
	}

	private void ClearSub()
	{
		selected = null;
		selections.Clear();
		foreach (AdvSelection spriteSelection in spriteSelections)
		{
			Engine.GraphicManager.RemoveClickEvent(spriteSelection.SpriteName);
		}
		spriteSelections.Clear();
		IsShowing = false;
		IsWaitInput = false;
	}

	internal void SelectWithTotalIndex(int index)
	{
		if (index < Selections.Count)
		{
			Select(index);
			return;
		}
		index -= Selections.Count;
		Select(SpriteSelections.get_Item(index));
	}

	void IAdvSaveData.OnClear()
	{
		Clear();
	}

	public void OnWrite(BinaryWriter writer)
	{
		writer.Write(1);
		writer.Write(Selections.Count);
		foreach (AdvSelection selection in Selections)
		{
			selection.Write(writer);
		}
		writer.Write(SpriteSelections.Count);
		foreach (AdvSelection spriteSelection in SpriteSelections)
		{
			spriteSelection.Write(writer);
		}
	}

	public void OnRead(BinaryReader reader)
	{
		ClearSub();
		int num = reader.ReadInt32();
		switch (num)
		{
		case 1:
		{
			int num3 = reader.ReadInt32();
			for (int j = 0; j < num3; j++)
			{
				AdvSelection item2 = new AdvSelection(reader, engine);
				selections.Add(item2);
			}
			num3 = reader.ReadInt32();
			for (int k = 0; k < num3; k++)
			{
				AdvSelection advSelection = new AdvSelection(reader, engine);
				spriteSelections.Add(advSelection);
				AddSpriteClickEvent(advSelection);
			}
			break;
		}
		case 0:
		{
			int num2 = reader.ReadInt32();
			for (int i = 0; i < num2; i++)
			{
				AdvSelection item = new AdvSelection(reader, engine);
				selections.Add(item);
			}
			break;
		}
		default:
			Debug.LogError(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.UnknownVersion, num));
			break;
		}
	}
}
