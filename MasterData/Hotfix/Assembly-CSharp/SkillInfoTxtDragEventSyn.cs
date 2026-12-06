using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.EventSystems;

public class SkillInfoTxtDragEventSyn : MonoBehaviour, IEndDragHandler, IEventSystemHandler, IBeginDragHandler, IDragHandler
{
	public void OnBeginDrag(PointerEventData IKDKPBFGCLO)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(1062u, null, IKDKPBFGCLO);
	}

	public void OnDrag(PointerEventData IKDKPBFGCLO)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(1064u, null, IKDKPBFGCLO);
	}

	public void OnEndDrag(PointerEventData IKDKPBFGCLO)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(1063u, null, IKDKPBFGCLO);
	}

	public SkillInfoTxtDragEventSyn()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
