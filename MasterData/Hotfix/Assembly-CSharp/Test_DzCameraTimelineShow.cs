using Cinemachine;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class Test_DzCameraTimelineShow : MonoBehaviour
{
	public Vector3 PlaySceneShowPos;

	public float m_StartTime = 2f;

	public float m_StayTime = 0.5f;

	public float m_EndTime = 2f;

	public uint CameraMouldID = 2u;

	public void NLDOADIGHNG()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(74u, true);
	}

	private void Update()
	{
	}

	public void GNIIKJJJALL()
	{
		if (LKPKEOCIFAI.PHGEJIPLAGF.Count == 3)
		{
			PEFHFPNAHAL message = new PEFHFPNAHAL
			{
				BJHIGAPDGBP = 4u,
				BHKOIFOOOLB = 4u,
				LFBGOBBCKDE = 16,
				IOGPPMLPBDE = 1000
			};
			LKPKEOCIFAI.PHGEJIPLAGF.Add(message);
		}
		ECFMPNHKMBF.GIDEHOJLNNB(1110022u, null, 4, PlaySceneShowPos);
	}

	public void LOBHEDHIPJC()
	{
		CinemachineImpulseSource component = gameObject.GetComponent<CinemachineImpulseSource>();
		if (!(component == null))
		{
			component.GenerateImpulse();
		}
	}

	public void MOEEIJKEIHH()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(74u, false);
	}

	public void KDAOAMLDGNJ()
	{
		HONCHOHGCFG.BGCAOHKJJFD = CameraMouldID;
		HONCHOHGCFG.CIGKMOLNOGN = m_StartTime;
		HONCHOHGCFG.FJKKANMMLGK = m_StayTime;
		HONCHOHGCFG.KFPOAHADFCM = m_EndTime;
		Singleton<MessageSystemEx>.Instance.SendMessage(1110017u, null);
	}
}
