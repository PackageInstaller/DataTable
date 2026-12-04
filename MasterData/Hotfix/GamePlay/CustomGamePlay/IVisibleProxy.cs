using System;

namespace CustomGamePlay;

public interface IVisibleProxy
{
	[Flags]
	public enum VisibleState
	{
		Visible = 0,
		OutsideFrustum = 1,
		OutOfRange = 2,
		Occluded = 4,
		Translucent = 8,
		UnKnow = 0x10
	}

	bool JustBecameVisible { get; set; }

	float CoverageRatio { get; set; }

	bool IsRenderedVisible();

	void SetOutLine(EOutlineState state);

	EOutlineState GetCurOutLineState();

	int GetCullingGroupLOD();

	VisibleState GetVisibleState();

	void UpdateVisibilityState();
}
