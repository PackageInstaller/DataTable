using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using UnityEngine;

namespace Lens.RenderPipeline;

[ExecuteAlways]
public class NodesTrail : MonoBehaviour
{
	public Transform[] Nodes;

	public float Time = 1f;

	public float Interval = 0.016f;

	public Gradient Gradient;

	public Material Material;

	public bool UseFade;

	public AnimationCurve TimeFadeCurve;

	public AnimationCurve AlphaFadeCurve;

	public bool MakeEmitterForPs;

	public ParticleSystem PS;

	public float EmitRate;

	public AnimationCurve AmountCurve;

	[Header("Debug")]
	public float fadetimer;

	internal Mesh MeshTrail;

	internal List<Vector3> Vertexes;

	internal int[] Triangles;

	private List<Vector3[]> posList;

	private List<Vector3[]> nodesList;

	private Vector3[] nodesPos;

	private Vector3[] lastNodes;

	private List<float> verttimer;

	private float entimer;

	private float FadeTimeScale = 1f;

	private float emitTimer;

	private bool isInit;

	private float actualTime;

	private void Start()
	{
		Init();
		ResetFadeTime();
	}

	private void OnEnable()
	{
		Init();
		ResetFadeTime();
		ResetEmitTime();
	}

	public void ResetFadeTime()
	{
		if (UseFade)
		{
			fadetimer = 0f;
		}
	}

	public void ResetEmitTime()
	{
		if (MakeEmitterForPs)
		{
			emitTimer = 0f;
		}
	}

	private void Init()
	{
		if (!isInit)
		{
			if (Vertexes == null)
			{
				Vertexes = new List<Vector3>();
			}
			if (nodesList == null)
			{
				nodesList = new List<Vector3[]>();
			}
			if (lastNodes == null)
			{
				lastNodes = new Vector3[Nodes.Length];
			}
			if (MeshTrail == null)
			{
				MeshTrail = AssetManager.Instance.NewMesh("NodesTrail");
			}
			if (verttimer == null)
			{
				verttimer = new List<float>();
			}
			isInit = true;
		}
	}

	private void OnDisable()
	{
		if (MeshTrail != null)
		{
			AssetManager.Instance.DestroyNewAsset(MeshTrail);
		}
		if (Vertexes != null)
		{
			Vertexes.Clear();
		}
		if (nodesList != null)
		{
			nodesList.Clear();
		}
		if (verttimer != null)
		{
			verttimer.Clear();
		}
		lastNodes = null;
		entimer = 0f;
		isInit = false;
		ResetFadeTime();
		ResetEmitTime();
	}

	private void OnDestroy()
	{
		AssetManager.Instance.DestroyNewAsset(MeshTrail);
		nodesList.Clear();
		Vertexes.Clear();
		verttimer.Clear();
	}

	private bool isNodesMoved()
	{
		if (lastNodes != null && lastNodes.Length == Nodes.Length)
		{
			for (int i = 0; i < Nodes.Length; i++)
			{
				if (nodesPos[i] != lastNodes[i])
				{
					return true;
				}
			}
			return false;
		}
		return true;
	}

	private void Update()
	{
		if (!isInit)
		{
			return;
		}
		float num = 1f;
		float num2 = 1f;
		if (UseFade)
		{
			fadetimer += UnityEngine.Time.deltaTime;
			num = TimeFadeCurve.Evaluate(Mathf.Clamp01(fadetimer / FadeTimeScale));
			num2 = AlphaFadeCurve.Evaluate(Mathf.Clamp01(fadetimer / Time));
			actualTime = Time * num;
		}
		else
		{
			actualTime = Time;
		}
		entimer += UnityEngine.Time.deltaTime;
		if (entimer >= Interval)
		{
			entimer -= Interval;
			nodesPos = new Vector3[Nodes.Length];
			for (int i = 0; i < Nodes.Length; i++)
			{
				nodesPos[i] = Nodes[i].position;
			}
			if (isNodesMoved())
			{
				lastNodes = nodesPos;
				nodesList.Add(nodesPos);
				for (int j = 0; j < Nodes.Length; j++)
				{
					Vertexes.Add(nodesPos[j]);
				}
				verttimer.Add(0f);
			}
		}
		for (int k = 0; k < verttimer.Count; k++)
		{
			verttimer.get_Item(k) += UnityEngine.Time.deltaTime;
			if (verttimer.get_Item(k) > actualTime)
			{
				nodesList.RemoveAt(0);
				for (int l = 0; l < Nodes.Length; l++)
				{
					Vertexes.RemoveAt(0);
				}
				verttimer.RemoveAt(0);
				k--;
			}
		}
		if (Vertexes.Count > Nodes.Length)
		{
			int num3 = Nodes.Length;
			int num4 = Vertexes.Count / Nodes.Length;
			int num5 = 2 * (num4 - 1) * (num3 - 1);
			int[] array = new int[3 * num5];
			array[0] = 0;
			array[1] = num3;
			array[2] = 1;
			int num6 = 1;
			int num7 = 0;
			int num8 = 0;
			while (num6 < num5)
			{
				int num9 = num6 * 3;
				if (num8 != num6 / ((num3 - 1) * 2) && num8++ != num8)
				{
					num7 = 1;
				}
				array[num9] = array[num9 - 2] + num7;
				array[num9 + 1] = array[num9 - 1] + num7;
				array[num9 + 2] = array[num9] + 1;
				num6++;
				num7 = 0;
			}
			Vector2[] array2 = new Vector2[Vertexes.Count];
			Color[] array3 = new Color[Vertexes.Count];
			float num10 = 1f / (float)(num4 - 1);
			float num11 = 1f / (float)(num3 - 1);
			for (int m = 0; m < num4; m++)
			{
				Color color = Gradient.Evaluate(1f - num10 * (float)m);
				color.a *= num2;
				for (int n = 0; n < num3; n++)
				{
					array2[m * num3 + n] = new Vector2(num10 * (float)m, num11 * (float)n);
					array3[m * num3 + n] = color;
				}
			}
			MeshTrail.Clear();
			MeshTrail.SetVertices(Vertexes);
			MeshTrail.SetColors(new List<Color>(array3));
			MeshTrail.triangles = array;
			MeshTrail.uv = array2;
			Graphics.DrawMesh(MeshTrail, Matrix4x4.identity, Material, gameObject.layer);
		}
		if (!MakeEmitterForPs || !(fadetimer < FadeTimeScale))
		{
			return;
		}
		emitTimer += UnityEngine.Time.deltaTime;
		float num12 = 1f / EmitRate;
		if (emitTimer > num12)
		{
			int num13 = (int)(emitTimer / num12 * AmountCurve.Evaluate(fadetimer / FadeTimeScale));
			emitTimer -= (float)num13 * num12;
			for (int num14 = 0; num14 < num13; num14++)
			{
				int num15 = Random.Range(0, Nodes.Length - 1);
				float num16 = Random.Range(0f, 1f);
				Vector3 position = (Nodes[num15 + 1].position - Nodes[num15].position) * num16 + Nodes[num15].position;
				ParticleSystem.EmitParams emitParams = new ParticleSystem.EmitParams
				{
					position = position
				};
				PS.Emit(emitParams, 1);
			}
		}
	}

	private void OnDrawGizmos()
	{
		if (Nodes != null)
		{
			for (int i = 0; i < Nodes.Length - 1 && (bool)Nodes[i]; i++)
			{
				Gizmos.DrawLine(Nodes[i].position, Nodes[i + 1].position);
			}
		}
	}
}
