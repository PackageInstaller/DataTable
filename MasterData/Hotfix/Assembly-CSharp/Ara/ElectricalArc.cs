using System;
using UnityEngine;

namespace Ara;

[RequireComponent(typeof(AraTrail))]
[ExecuteInEditMode]
public class ElectricalArc : MonoBehaviour, HNJBJEIAAKK
{
	private AraTrail CAMPELKPAMJ;

	public bool EnableLine = true;

	[Tooltip("起始")]
	public Transform source;

	public Vector3 startPos;

	[Tooltip("目标")]
	public Transform target;

	public Vector3 endPos;

	public int points = 20;

	public float burstInterval = 0.5f;

	public float burstRandom = 0.2f;

	public float speedRandom = 2f;

	public float positionRandom = 0.1f;

	private float MGMLOLGNCMG;

	private void Update()
	{
		MGMLOLGNCMG += Time.deltaTime;
		if (MGMLOLGNCMG >= burstInterval)
		{
			AOOBFKDJFKC();
			MGMLOLGNCMG = (0f - burstInterval) * UnityEngine.Random.value * burstRandom;
		}
	}

	private void ELOECEAFDKB(Transform CONEILLICCH, Transform IEELGIJIDAL)
	{
		source = CONEILLICCH;
		target = IEELGIJIDAL;
	}

	void HNJBJEIAAKK.HHGEHNDAANL(Transform CONEILLICCH, Transform IEELGIJIDAL)
	{
		//ILSpy generated this explicit interface implementation from .override directive in ELOECEAFDKB
		this.ELOECEAFDKB(CONEILLICCH, IEELGIJIDAL);
	}

	public Vector3 PBKNNCLGFGJ()
	{
		if (source == null)
		{
			return startPos;
		}
		return source.position;
	}

	private void ELOECEAFDKB(Vector3 IELCECJECBE, Vector3 AFEANGCIHIP)
	{
		source = null;
		target = null;
		startPos = IELCECJECBE;
		endPos = AFEANGCIHIP;
	}

	void HNJBJEIAAKK.HHGEHNDAANL(Vector3 IELCECJECBE, Vector3 AFEANGCIHIP)
	{
		//ILSpy generated this explicit interface implementation from .override directive in ELOECEAFDKB
		this.ELOECEAFDKB(IELCECJECBE, AFEANGCIHIP);
	}

	private void OnDisable()
	{
		CAMPELKPAMJ.points.Clear();
	}

	private void AOOBFKDJFKC()
	{
		if (Time.timeScale == 0f)
		{
			return;
		}
		CAMPELKPAMJ.points.Clear();
		if (EnableLine)
		{
			for (int i = 0; i < points; i++)
			{
				float num = (float)i / (float)(points - 1);
				float num2 = Mathf.Sin(num * (float)Math.PI);
				Vector3 vector = Vector3.Lerp(PBKNNCLGFGJ(), DIFCLBFJGFD(), num);
				CAMPELKPAMJ.points.Add(new AraTrail.EIJLHFDGNEF(vector + UnityEngine.Random.onUnitSphere * positionRandom * num2, UnityEngine.Random.onUnitSphere * speedRandom * num2, Vector3.up, Vector3.forward, Color.white, 1f, 0f, burstInterval * 2f));
			}
		}
	}

	public Vector3 DIFCLBFJGFD()
	{
		if (target == null)
		{
			return endPos;
		}
		return target.position;
	}

	private void OnEnable()
	{
		CAMPELKPAMJ = GetComponent<AraTrail>();
		CAMPELKPAMJ.emit = false;
	}
}
