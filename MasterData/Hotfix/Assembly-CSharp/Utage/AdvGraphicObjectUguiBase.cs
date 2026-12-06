using UnityEngine;

namespace Utage;

public abstract class AdvGraphicObjectUguiBase : AdvGraphicBase
{
	protected abstract Material Material { get; set; }

	public override void Init(AdvGraphicObject parentObject)
	{
		base.Init(parentObject);
		AddGraphicComponentOnInit();
		if (GetComponent<IAdvClickEvent>() == null)
		{
			gameObject.AddComponent<AdvClickEvent>();
		}
	}

	protected abstract void AddGraphicComponentOnInit();

	internal override void Scale(AdvGraphicInfo graphic, bool force = false)
	{
		(transform as RectTransform).localScale = graphic.Scale;
	}

	internal override void Alignment(Alignment alignment, AdvGraphicInfo graphic)
	{
		RectTransform rectTransform = transform as RectTransform;
		rectTransform.pivot = graphic.Pivot;
		if (alignment == Utage.Alignment.None)
		{
			rectTransform.anchoredPosition = graphic.Position;
			Vector3 localPosition = rectTransform.localPosition;
			localPosition.z = graphic.Position.z;
			rectTransform.localPosition = localPosition;
			return;
		}
		Vector2 alignmentValue = AlignmentUtil.GetAlignmentValue(alignment);
		Vector2 anchorMin = (rectTransform.anchorMax = alignmentValue);
		rectTransform.anchorMin = anchorMin;
		Vector3 vector2 = rectTransform.pivot - alignmentValue;
		vector2.Scale(LHNGKALMHLN.LGOENEEOLFM(rectTransform));
		Vector3 vector3 = graphic.Position + vector2;
		rectTransform.anchoredPosition = vector3;
		Vector3 localPosition2 = rectTransform.localPosition;
		localPosition2.z = vector3.z;
		rectTransform.localPosition = localPosition2;
	}

	protected AdvGraphicObjectUguiBase()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}
}
