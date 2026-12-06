using System;
using System.Collections.Generic;
using UnityEngine;

public class BoneShakeCtrl : MonoBehaviour
{
	[Serializable]
	public class BoneShakeData
	{
		public Transform bone;

		public AnimationCurve curve;

		public float duration = 0.25f;

		private float m_ElaseTIme = 10f;

		public void KBIEPEIGKDF(float PBJNMIALFIJ, Vector3 MKEMAJFGGCH)
		{
			m_ElaseTIme += PBJNMIALFIJ;
			if (m_ElaseTIme <= duration && duration != 0f)
			{
				float time = Mathf.Clamp01(m_ElaseTIme / duration);
				MKEMAJFGGCH.y = 1f / Mathf.Tan((float)Math.PI / 180f * curve.Evaluate(time));
				Vector3 eulerAngles = Quaternion.FromToRotation(Vector3.up, MKEMAJFGGCH).eulerAngles;
				bone.Rotate(eulerAngles, Space.World);
			}
		}

		public void GGOGFFIJDCF()
		{
			m_ElaseTIme = 0f;
		}
	}

	public List<BoneShakeData> config;

	public float randomAngle = 10f;

	private Vector3 DMGPHGFGBAN;

	public List<uint> soundIds;

	private Transform BCEEHPJFLFE;

	public void GGOGFFIJDCF(Vector3 ANLOJLHHDDM, float HHFFBFDGKMA = 1f)
	{
		if (config == null)
		{
			return;
		}
		ANLOJLHHDDM.y = 0f;
		ANLOJLHHDDM = ANLOJLHHDDM.normalized;
		Quaternion quaternion = Quaternion.AngleAxis((UnityEngine.Random.value - 0.5f) * 2f * randomAngle, Vector3.up);
		DMGPHGFGBAN = quaternion * ANLOJLHHDDM * HHFFBFDGKMA;
		foreach (BoneShakeData item in config)
		{
			item.GGOGFFIJDCF();
		}
	}

	private void HHLLMNHIMMG()
	{
		if (BCEEHPJFLFE != null)
		{
			Vector3 aNLOJLHHDDM = transform.position - BCEEHPJFLFE.position;
			GGOGFFIJDCF(aNLOJLHHDDM);
		}
	}

	private void LateUpdate()
	{
		if (config == null)
		{
			return;
		}
		float deltaTime = Time.deltaTime;
		foreach (BoneShakeData item in config)
		{
			item.KBIEPEIGKDF(deltaTime, DMGPHGFGBAN);
		}
	}
}
