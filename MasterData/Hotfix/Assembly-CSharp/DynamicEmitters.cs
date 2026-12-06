using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
[RequireComponent(typeof(ParticleSystem))]
public class DynamicEmitters : MonoBehaviour
{
	private const int GLEDILDKFGM = 128;

	private const int MPMMKDJLJFM = 1024;

	[Header("网格/材质")]
	public Mesh mesh;

	public Material material;

	[Header("动态粒子")]
	public ParticleSystem dynamicParticleSystem;

	[Header("最大动态粒子数量")]
	[Range(1f, 128f)]
	public int MaxDynamicParticles = 100;

	private ParticleSystem NGFALKMLMCJ;

	[Range(1f, 1024f)]
	[Header("最大静态粒子数量")]
	public int MaxStaticParticles = 1000;

	[Header("触发力场")]
	public List<ParticleSystemForceField> forceFieldList;

	[Header("触发间隔时间")]
	public float triggerInterval = 0.1f;

	[Header("落地躺平")]
	public bool isLyingFlat;

	[Header("躺平时间（秒）")]
	public float lyingFlatTime = 0.3f;

	[Header("躺平时高度偏移")]
	public float heightOffset = -0.001f;

	[Header("躺平时朝向")]
	public Vector3 lyingDir = Vector3.up;

	private float IGGJIGCDGHA;

	private ParticleSystem.Particle[] NNLBGNKOBGD = new ParticleSystem.Particle[1024];

	private void HMLOILGCDNM(ParticleSystem.Particle IKFIGPANENK)
	{
		if (!(dynamicParticleSystem == null))
		{
			ParticleSystem.EmitParams emitParams = new ParticleSystem.EmitParams
			{
				position = IKFIGPANENK.position,
				rotation = IKFIGPANENK.rotation,
				rotation3D = IKFIGPANENK.rotation3D,
				startColor = IKFIGPANENK.GetCurrentColor(NGFALKMLMCJ),
				startSize = IKFIGPANENK.GetCurrentSize(NGFALKMLMCJ),
				startSize3D = IKFIGPANENK.GetCurrentSize3D(NGFALKMLMCJ),
				velocity = Vector3.zero
			};
			dynamicParticleSystem.Emit(emitParams, 1);
		}
	}

	private void Update()
	{
		IGGJIGCDGHA += Time.deltaTime;
		if (!(IGGJIGCDGHA < triggerInterval))
		{
			IGGJIGCDGHA = 0f;
			KJHADOABKOE();
		}
	}

	private void KJHADOABKOE()
	{
		int particles = NGFALKMLMCJ.GetParticles(NNLBGNKOBGD);
		if (particles == 0)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < particles; i++)
		{
			bool flag2 = false;
			ParticleSystem.Particle particle = NNLBGNKOBGD[i];
			foreach (ParticleSystemForceField forceField in forceFieldList)
			{
				if (!(forceField == null))
				{
					Vector3 position = forceField.transform.position;
					float endRange = forceField.endRange;
					float num = endRange * endRange;
					if ((particle.position - position).sqrMagnitude <= num)
					{
						HMLOILGCDNM(particle);
						particle.remainingLifetime = 0f;
						NNLBGNKOBGD[i] = particle;
						flag = true;
						flag2 = true;
					}
				}
			}
			bool flag3 = isLyingFlat && particle.startLifetime - particle.remainingLifetime < lyingFlatTime * 2f;
			if (!flag2 & flag3)
			{
				Vector3 forward = ((Vector3.Dot(Quaternion.Euler(particle.rotation3D) * Vector3.forward, lyingDir) > 0f) ? lyingDir : (-lyingDir));
				float t = Mathf.Clamp01(triggerInterval / lyingFlatTime);
				Quaternion a = Quaternion.Euler(particle.rotation3D);
				Quaternion b = Quaternion.LookRotation(forward, Quaternion.Euler(particle.rotation3D) * Vector3.up);
				particle.rotation3D = Quaternion.Slerp(a, b, t).eulerAngles;
				Vector3 position2 = particle.position;
				float b2 = position2.y + heightOffset;
				position2.y = Mathf.Lerp(position2.y, b2, t);
				particle.position = position2;
				NNLBGNKOBGD[i] = particle;
				flag = true;
			}
		}
		if (flag)
		{
			NGFALKMLMCJ.SetParticles(NNLBGNKOBGD, particles);
		}
	}

	private void OnEnable()
	{
		NGFALKMLMCJ = GetComponent<ParticleSystem>();
	}
}
