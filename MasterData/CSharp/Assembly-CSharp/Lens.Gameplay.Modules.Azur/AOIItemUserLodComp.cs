using System.Collections.Generic;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;

namespace Lens.Gameplay.Modules.Azur;

public class AOIItemUserLodComp : IClass
{
	private List<float> m_updateCheckDistList = new List<float> { 60f, 2.1474836E+09f };

	private List<EcMovementLod> m_updateFrameCountList = new List<EcMovementLod>
	{
		EcMovementLod.HighLevel,
		EcMovementLod.CloseAll
	};

	public int m_curFrame;

	public float m_updateSqrDist;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		Reset();
	}

	public void Init()
	{
	}

	public void Reset()
	{
		m_curFrame = 0;
		m_updateSqrDist = 0f;
	}
}
