using System;
using System.Collections.Generic;
using UnityEngine;

namespace LightningBolt;

[RequireComponent(typeof(LineRenderer))]
public class LightningBoltScript : MonoBehaviour
{
	[Tooltip("The game object where the lightning will emit from. If null, StartPosition is used.")]
	public GameObject StartObject;

	[Tooltip("The start position where the lightning will emit from. This is in world space if StartObject is null, otherwise this is offset from StartObject position.")]
	public Vector3 StartPosition;

	[Tooltip("The game object where the lightning will end at. If null, EndPosition is used.")]
	public GameObject EndObject;

	[Tooltip("The end position where the lightning will end at. This is in world space if EndObject is null, otherwise this is offset from EndObject position.")]
	public Vector3 EndPosition;

	[Range(0f, 8f)]
	[Tooltip("How manu generations? Higher numbers create more line segments.")]
	public int Generations = 6;

	[Range(0.01f, 1f)]
	[Tooltip("How long each bolt should last before creating a new bolt. In ManualMode, the bolt will simply disappear after this amount of seconds.")]
	public float Duration = 0.05f;

	private float IGGJIGCDGHA;

	[Range(0f, 1f)]
	[Tooltip("How chaotic should the lightning be? (0-1)")]
	public float ChaosFactor = 0.15f;

	[Tooltip("In manual mode, the trigger method must be called to create a bolt")]
	public bool ManualMode;

	[Range(1f, 64f)]
	[Tooltip("The number of rows in the texture. Used for animation.")]
	public int Rows = 1;

	[Range(1f, 64f)]
	[Tooltip("The number of columns in the texture. Used for animation.")]
	public int Columns = 1;

	[Tooltip("The animation mode for the lightning")]
	public LMKGNAEMEDH AnimationMode = LMKGNAEMEDH.PingPong;

	[Tooltip("StartWidth")]
	public float StartWidth = 0.1f;

	[Tooltip("EndWidth")]
	public float EndWidth = 0.1f;

	[Tooltip("BlinkSpeed")]
	public float BlinkSpeed = 1f;

	[Tooltip("MinAlpha")]
	public float MinAlpha = 0.2f;

	[Tooltip("MaxAlpha")]
	public float MaxAlpha = 1f;

	[NonSerialized]
	[HideInInspector]
	public System.Random RandomGenerator = new System.Random();

	private LineRenderer PAFKJFGCDFD;

	private List<KeyValuePair<Vector3, Vector3>> IHFJDBBJPDI = new List<KeyValuePair<Vector3, Vector3>>();

	private int INLLLLLKLDA;

	private Vector2 MICLJJNHJEA;

	private Vector2[] FKJKKDKOKGK;

	private int AKFBPGIICHG;

	private int NHHDPDOOEGH = 1;

	private bool OFNGMGJKNGB;

	public void EFGKKBODGGL()
	{
		MICLJJNHJEA = new Vector2(1f / (float)Columns, 1f / (float)Rows);
		PAFKJFGCDFD.material.mainTextureScale = MICLJJNHJEA;
		FKJKKDKOKGK = new Vector2[Rows * Columns];
		for (int i = 0; i < Rows; i++)
		{
			for (int j = 0; j < Columns; j++)
			{
				FKJKKDKOKGK[j + i * Columns] = new Vector2((float)j / (float)Columns, (float)i / (float)Rows);
			}
		}
	}

	private void BLFNJAJGJLK()
	{
		int num = IHFJDBBJPDI.Count - INLLLLLKLDA + 1;
		PAFKJFGCDFD.positionCount = num;
		if (num >= 1)
		{
			int num2 = 0;
			PAFKJFGCDFD.SetPosition(num2++, IHFJDBBJPDI.get_Item(INLLLLLKLDA).Key);
			for (int i = INLLLLLKLDA; i < IHFJDBBJPDI.Count; i++)
			{
				PAFKJFGCDFD.SetPosition(num2++, IHFJDBBJPDI.get_Item(i).Value);
			}
			IHFJDBBJPDI.Clear();
			PAFKJFGCDFD.startWidth = StartWidth;
			PAFKJFGCDFD.endWidth = EndWidth;
			float t = Mathf.PingPong(Time.time * BlinkSpeed, 1f);
			float a = Mathf.Lerp(MinAlpha, MaxAlpha, t);
			Color startColor = PAFKJFGCDFD.startColor;
			Color endColor = PAFKJFGCDFD.endColor;
			startColor.a = a;
			endColor.a = a;
			PAFKJFGCDFD.startColor = startColor;
			PAFKJFGCDFD.endColor = endColor;
			PPGOCAFCKEB();
		}
	}

	private void Start()
	{
		OFNGMGJKNGB = Camera.main != null && Camera.main.orthographic;
		PAFKJFGCDFD = GetComponent<LineRenderer>();
		PAFKJFGCDFD.positionCount = 0;
		EFGKKBODGGL();
	}

	private void Update()
	{
		OFNGMGJKNGB = Camera.main != null && Camera.main.orthographic;
		if (IGGJIGCDGHA <= 0f)
		{
			if (ManualMode)
			{
				IGGJIGCDGHA = Duration;
				PAFKJFGCDFD.positionCount = 0;
			}
			else
			{
				BHJJHABHLIL();
			}
		}
		IGGJIGCDGHA -= Time.deltaTime;
	}

	private void PPGOCAFCKEB()
	{
		if (AnimationMode == LMKGNAEMEDH.None)
		{
			PAFKJFGCDFD.material.mainTextureOffset = FKJKKDKOKGK[0];
			return;
		}
		int num;
		if (AnimationMode == LMKGNAEMEDH.PingPong)
		{
			num = AKFBPGIICHG;
			AKFBPGIICHG += NHHDPDOOEGH;
			if (AKFBPGIICHG >= FKJKKDKOKGK.Length)
			{
				AKFBPGIICHG = FKJKKDKOKGK.Length - 2;
				NHHDPDOOEGH = -1;
			}
			else if (AKFBPGIICHG < 0)
			{
				AKFBPGIICHG = 1;
				NHHDPDOOEGH = 1;
			}
		}
		else if (AnimationMode == LMKGNAEMEDH.Loop)
		{
			num = AKFBPGIICHG++;
			if (AKFBPGIICHG >= FKJKKDKOKGK.Length)
			{
				AKFBPGIICHG = 0;
			}
		}
		else
		{
			num = RandomGenerator.Next(0, FKJKKDKOKGK.Length);
		}
		if (num >= 0 && num < FKJKKDKOKGK.Length)
		{
			PAFKJFGCDFD.material.mainTextureOffset = FKJKKDKOKGK[num];
		}
		else
		{
			PAFKJFGCDFD.material.mainTextureOffset = FKJKKDKOKGK[0];
		}
	}

	public void BHJJHABHLIL()
	{
		IGGJIGCDGHA = Duration + Mathf.Min(0f, IGGJIGCDGHA);
		Vector3 cONEILLICCH = ((!(StartObject == null)) ? (StartObject.transform.position + StartPosition) : StartPosition);
		Vector3 jCECOLIPJCB = ((!(EndObject == null)) ? (EndObject.transform.position + EndPosition) : EndPosition);
		INLLLLLKLDA = 0;
		IMHLFNBPBBN(cONEILLICCH, jCECOLIPJCB, Generations, Generations, 0f);
		BLFNJAJGJLK();
	}

	public void CEMBCDLHONK(ref Vector3 CONEILLICCH, ref Vector3 JCECOLIPJCB, float MKPGPDOFIEE, out Vector3 PLDNADKNAIA)
	{
		if (OFNGMGJKNGB)
		{
			Vector3 normalized = (JCECOLIPJCB - CONEILLICCH).normalized;
			Vector3 vector = new Vector3(0f - normalized.y, normalized.x, normalized.z);
			float num = (float)RandomGenerator.NextDouble() * MKPGPDOFIEE * 2f - MKPGPDOFIEE;
			PLDNADKNAIA = vector * num;
		}
		else
		{
			Vector3 AJENOMNLNID = (JCECOLIPJCB - CONEILLICCH).normalized;
			OKICIOAOGIC(ref AJENOMNLNID, out var JHFANBOIACB);
			float num2 = ((float)RandomGenerator.NextDouble() + 0.1f) * MKPGPDOFIEE;
			float angle = (float)RandomGenerator.NextDouble() * 360f;
			PLDNADKNAIA = Quaternion.AngleAxis(angle, AJENOMNLNID) * JHFANBOIACB * num2;
		}
	}

	private void IMHLFNBPBBN(Vector3 CONEILLICCH, Vector3 JCECOLIPJCB, int AFPNBBOHOEO, int OAEAFDMINFK, float MKPGPDOFIEE)
	{
		if (AFPNBBOHOEO < 0 || AFPNBBOHOEO > 8)
		{
			return;
		}
		if (OFNGMGJKNGB)
		{
			CONEILLICCH.z = (JCECOLIPJCB.z = Mathf.Min(CONEILLICCH.z, JCECOLIPJCB.z));
		}
		IHFJDBBJPDI.Add(new KeyValuePair<Vector3, Vector3>(CONEILLICCH, JCECOLIPJCB));
		if (AFPNBBOHOEO == 0)
		{
			return;
		}
		if (MKPGPDOFIEE <= 0f)
		{
			MKPGPDOFIEE = (JCECOLIPJCB - CONEILLICCH).magnitude * ChaosFactor;
		}
		while (AFPNBBOHOEO-- > 0)
		{
			int iNLLLLLKLDA = INLLLLLKLDA;
			INLLLLLKLDA = IHFJDBBJPDI.Count;
			for (int i = iNLLLLLKLDA; i < INLLLLLKLDA; i++)
			{
				CONEILLICCH = IHFJDBBJPDI.get_Item(i).Key;
				JCECOLIPJCB = IHFJDBBJPDI.get_Item(i).Value;
				Vector3 vector = (CONEILLICCH + JCECOLIPJCB) * 0.5f;
				CEMBCDLHONK(ref CONEILLICCH, ref JCECOLIPJCB, MKPGPDOFIEE, out var PLDNADKNAIA);
				vector += PLDNADKNAIA;
				IHFJDBBJPDI.Add(new KeyValuePair<Vector3, Vector3>(CONEILLICCH, vector));
				IHFJDBBJPDI.Add(new KeyValuePair<Vector3, Vector3>(vector, JCECOLIPJCB));
			}
			MKPGPDOFIEE *= 0.5f;
		}
	}

	private void OKICIOAOGIC(ref Vector3 AJENOMNLNID, out Vector3 JHFANBOIACB)
	{
		if (AJENOMNLNID == Vector3.zero)
		{
			JHFANBOIACB = Vector3.right;
			return;
		}
		float x = AJENOMNLNID.x;
		float y = AJENOMNLNID.y;
		float z = AJENOMNLNID.z;
		float num = Mathf.Abs(x);
		float num2 = Mathf.Abs(y);
		float num3 = Mathf.Abs(z);
		float num4;
		float num5;
		float num6;
		if (num >= num2 && num2 >= num3)
		{
			num4 = 1f;
			num5 = 1f;
			num6 = (0f - (y * num4 + z * num5)) / x;
		}
		else if (num2 >= num3)
		{
			num6 = 1f;
			num5 = 1f;
			num4 = (0f - (x * num6 + z * num5)) / y;
		}
		else
		{
			num6 = 1f;
			num4 = 1f;
			num5 = (0f - (x * num6 + y * num4)) / z;
		}
		JHFANBOIACB = new Vector3(num6, num4, num5).normalized;
	}
}
