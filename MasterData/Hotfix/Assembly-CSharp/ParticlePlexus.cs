using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class ParticlePlexus : MonoBehaviour
{
	public float maxDistance = 1f;

	public int maxConnections = 5;

	public int maxLineRenderers = 100;

	private ParticleSystem PDKCDAFBAFK;

	private ParticleSystem.Particle[] JHCBBHFNIHJ;

	private ParticleSystem.MainModule IOOIIBJELAP;

	public LineRenderer lineRendererTemplate;

	private List<LineRenderer> CEFMPIPBKEE = new List<LineRenderer>();

	private Transform DBJOIDADKOE;

	private Dictionary<int, int> KAJENGOBEBG = new Dictionary<int, int>();

	private void Start()
	{
		PDKCDAFBAFK = GetComponent<ParticleSystem>();
		IOOIIBJELAP = PDKCDAFBAFK.main;
	}

	private void LateUpdate()
	{
		int maxParticles = IOOIIBJELAP.maxParticles;
		if (JHCBBHFNIHJ == null || JHCBBHFNIHJ.Length < maxParticles)
		{
			JHCBBHFNIHJ = new ParticleSystem.Particle[maxParticles];
		}
		int num = 0;
		int num2 = CEFMPIPBKEE.Count;
		if (num2 > maxLineRenderers)
		{
			for (int i = maxLineRenderers; i < num2; i++)
			{
				UnityEngine.Object.Destroy(CEFMPIPBKEE.get_Item(i).gameObject);
			}
			int num3 = num2 - maxLineRenderers;
			CEFMPIPBKEE.RemoveRange(maxLineRenderers, num3);
			num2 -= num3;
		}
		if (maxConnections > 0 && maxLineRenderers > 0)
		{
			PDKCDAFBAFK.GetParticles(JHCBBHFNIHJ);
			int particleCount = PDKCDAFBAFK.particleCount;
			float num4 = maxDistance * maxDistance;
			ParticleSystemSimulationSpace simulationSpace = IOOIIBJELAP.simulationSpace;
			switch (simulationSpace)
			{
			case ParticleSystemSimulationSpace.Local:
				DBJOIDADKOE = transform;
				break;
			case ParticleSystemSimulationSpace.Custom:
				DBJOIDADKOE = IOOIIBJELAP.customSimulationSpace;
				break;
			case ParticleSystemSimulationSpace.World:
				DBJOIDADKOE = transform;
				break;
			default:
				throw new NotSupportedException($"Unsupported simulation space '{Enum.GetName(typeof(ParticleSystemSimulationSpace), IOOIIBJELAP.simulationSpace)}'.");
			}
			for (int j = 0; j < particleCount; j++)
			{
				if (num == maxLineRenderers)
				{
					break;
				}
				Vector3 position = JHCBBHFNIHJ[j].position;
				int num5 = 0;
				for (int k = j + 1; k < particleCount; k++)
				{
					Vector3 position2 = JHCBBHFNIHJ[k].position;
					int key = k;
					if (Vector3.SqrMagnitude(position - position2) <= num4)
					{
						LineRenderer item;
						if (num == num2)
						{
							item = UnityEngine.Object.Instantiate(lineRendererTemplate, DBJOIDADKOE, worldPositionStays: false);
							CEFMPIPBKEE.Add(item);
							num2++;
						}
						item = CEFMPIPBKEE.get_Item(num);
						if (KAJENGOBEBG.ContainsKey(key))
						{
							KAJENGOBEBG.set_Item(key, num);
						}
						else
						{
							KAJENGOBEBG.Add(key, num);
						}
						item.enabled = true;
						item.useWorldSpace = simulationSpace == ParticleSystemSimulationSpace.World;
						item.SetPosition(0, position);
						item.SetPosition(1, position2);
						num++;
						num5++;
						if (num5 == maxConnections || num == maxLineRenderers)
						{
							break;
						}
					}
				}
			}
		}
		for (int l = num; l < num2; l++)
		{
			CEFMPIPBKEE.get_Item(l).enabled = false;
		}
	}

	private void Update()
	{
		foreach (KeyValuePair<int, int> item in KAJENGOBEBG)
		{
			_ = CEFMPIPBKEE.get_Item(item.Value).startColor;
			_ = CEFMPIPBKEE.get_Item(item.Value).endColor;
			Color32 currentColor = JHCBBHFNIHJ[item.Key].GetCurrentColor(PDKCDAFBAFK);
			CEFMPIPBKEE.get_Item(item.Value).startColor = currentColor;
			CEFMPIPBKEE.get_Item(item.Value).endColor = currentColor;
		}
	}
}
