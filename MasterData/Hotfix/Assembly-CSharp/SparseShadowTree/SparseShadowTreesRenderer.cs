using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SparseShadowTree;

public class SparseShadowTreesRenderer : MonoBehaviour
{
	public Vector3 planePosition = Vector3.zero;

	public Vector3 planeSize = Vector3.one;

	public float gizmosGridSize = 0.1f;

	public float shadowBias;

	public bool debugEnabled;

	public JIGGBAPIHOL debugMode;

	private Matrix4x4[] DOOJGLJMIMF;

	private uint[] NEAOFPFFDNC;

	private uint[] AAHLHKFJLCD;

	private ComputeBuffer CNMGOIPBDJA;

	private ComputeBuffer HJAHGHGFFKJ;

	private ComputeBuffer NAOCCCODOMP;

	private bool ONEENELAIIL;

	private Vector3 JMFOKBLIJFJ;

	private int MPDKDKGDONF;

	private int NHBGGDMCNFK;

	private float IIPOBAPGENA;

	private Matrix4x4 BMJGELPJMBM;

	private const int FABONMANDMK = 4096;

	private const int ECFHBODAMPP = 128;

	private const int APEPMGHOLAG = 6;

	private const int LAEOBBHJGFK = 1024;

	public void NKNEIOMHCII()
	{
		NKMEFIFKECJ();
		KBOKEGJDMHF();
	}

	private void OnEnable()
	{
		NKNEIOMHCII();
	}

	private void Update()
	{
		Shader.SetGlobalFloat("_SparseShadowTreesShadowBias", shadowBias);
	}

	private void GCOIBHGFMOC()
	{
		CNMGOIPBDJA?.Release();
		HJAHGHGFFKJ?.Release();
		NAOCCCODOMP?.Release();
		DOOJGLJMIMF = null;
		NEAOFPFFDNC = null;
		AAHLHKFJLCD = null;
		Shader.DisableKeyword("_SPARSE_SHADOW_TREES");
		Shader.DisableKeyword("_USE_HALF_PRECISION_PER_LEAF_NODE");
	}

	private void OnDisable()
	{
		GCOIBHGFMOC();
	}

	private void NKMEFIFKECJ()
	{
		Scene activeScene = SceneManager.GetActiveScene();
		string path = activeScene.path;
		string text = activeScene.name;
		string text2 = "Assets/";
		string directoryName = Path.GetDirectoryName(path.Substring(path.IndexOf(text2) + text2.Length));
		directoryName = directoryName.Replace('\\', '/');
		string path2 = Application.dataPath + "/" + directoryName + "/" + text + "_SSF.bytes";
		string path3 = Application.dataPath + "/" + directoryName + "/" + text + "_SST.bytes";
		string path4 = Application.dataPath + "/" + directoryName + "/" + text + "_SST_PROP.bytes";
		using (FileStream fileStream = new FileStream(path3, FileMode.Open, FileAccess.Read))
		{
			using BinaryReader binaryReader = new BinaryReader(fileStream);
			NEAOFPFFDNC = new uint[fileStream.Length / 4];
			for (int i = 0; i < NEAOFPFFDNC.Length; i++)
			{
				NEAOFPFFDNC[i] = binaryReader.ReadUInt32();
			}
			HJAHGHGFFKJ?.Release();
			HJAHGHGFFKJ = new ComputeBuffer(NEAOFPFFDNC.Length, 4);
			HJAHGHGFFKJ.SetData(NEAOFPFFDNC);
		}
		using (FileStream fileStream2 = new FileStream(path2, FileMode.Open, FileAccess.Read))
		{
			using BinaryReader binaryReader2 = new BinaryReader(fileStream2);
			AAHLHKFJLCD = new uint[fileStream2.Length / 4];
			for (int j = 0; j < AAHLHKFJLCD.Length; j++)
			{
				AAHLHKFJLCD[j] = binaryReader2.ReadUInt32();
			}
			NAOCCCODOMP?.Release();
			NAOCCCODOMP = new ComputeBuffer(AAHLHKFJLCD.Length, 4);
			NAOCCCODOMP.SetData(AAHLHKFJLCD);
		}
		using FileStream input = new FileStream(path4, FileMode.Open, FileAccess.Read);
		using BinaryReader binaryReader3 = new BinaryReader(input);
		MPDKDKGDONF = (int)binaryReader3.ReadSingle();
		NHBGGDMCNFK = (int)binaryReader3.ReadSingle();
		IIPOBAPGENA = binaryReader3.ReadSingle();
		ONEENELAIIL = binaryReader3.ReadSingle() > 0.5f;
		JMFOKBLIJFJ = new Vector3(binaryReader3.ReadSingle(), binaryReader3.ReadSingle(), binaryReader3.ReadSingle());
		for (int k = 0; k < 16; k++)
		{
			BMJGELPJMBM.set_Item(k, binaryReader3.ReadSingle());
		}
		DOOJGLJMIMF = new Matrix4x4[MPDKDKGDONF * NHBGGDMCNFK];
		Matrix4x4 zero = Matrix4x4.zero;
		for (int l = 0; l < MPDKDKGDONF; l++)
		{
			for (int m = 0; m < NHBGGDMCNFK; m++)
			{
				for (int n = 0; n < 16; n++)
				{
					zero.set_Item(n, binaryReader3.ReadSingle());
				}
				DOOJGLJMIMF[l * NHBGGDMCNFK + m] = zero;
			}
		}
		CNMGOIPBDJA?.Release();
		CNMGOIPBDJA = new ComputeBuffer(DOOJGLJMIMF.Length * 16, 4);
		CNMGOIPBDJA.SetData(DOOJGLJMIMF);
	}

	private void KBOKEGJDMHF()
	{
		Shader.SetGlobalBuffer("_WorldToShadowSpaceMatrixArrBuffer", CNMGOIPBDJA);
		Shader.SetGlobalBuffer("_SparseShadowForest", NAOCCCODOMP);
		Shader.SetGlobalBuffer("_EncodedSparseShadowTrees", HJAHGHGFFKJ);
		Shader.SetGlobalFloat("_SparseShadowTreesShadowBias", shadowBias);
		Shader.SetGlobalFloat("_SparseShadowTreesChunkSize", IIPOBAPGENA);
		Shader.SetGlobalInt("_SparseShadowTreesRows", MPDKDKGDONF);
		Shader.SetGlobalInt("_SparseShadowTreesColumns", NHBGGDMCNFK);
		Shader.SetGlobalVector("_SparseShadowTreesBakingRectLeftTopPos", JMFOKBLIJFJ);
		Shader.SetGlobalMatrix("_SparseShadowTreesWorldToBakingRectMatrix", BMJGELPJMBM);
		Shader.EnableKeyword("_SPARSE_SHADOW_TREES");
		if (ONEENELAIIL)
		{
			Shader.EnableKeyword("_USE_HALF_PRECISION_PER_LEAF_NODE");
		}
		else
		{
			Shader.DisableKeyword("_USE_HALF_PRECISION_PER_LEAF_NODE");
		}
	}

	private void OnDrawGizmos()
	{
		if (!debugEnabled || NEAOFPFFDNC == null || AAHLHKFJLCD == null || DOOJGLJMIMF == null)
		{
			return;
		}
		float num = planePosition.x - planeSize.x / 2f;
		float num2 = planePosition.z - planeSize.z / 2f;
		int num3 = (int)(planeSize.z / gizmosGridSize);
		int num4 = (int)(planeSize.x / gizmosGridSize);
		if (num3 * num4 > 250000)
		{
			return;
		}
		for (int i = 0; i < num3; i++)
		{
			for (int j = 0; j < num4; j++)
			{
				Vector3 vector = new Vector3((float)j * gizmosGridSize + num, planePosition.y, (float)i * gizmosGridSize + num2);
				Vector3 vector2 = BMJGELPJMBM.MultiplyPoint(vector);
				Vector3 vector3 = BMJGELPJMBM.MultiplyPoint(JMFOKBLIJFJ);
				int num5 = (int)((vector2.x - vector3.x) / IIPOBAPGENA);
				int num6 = (int)((vector3.z - vector2.z) / IIPOBAPGENA) * NHBGGDMCNFK + num5;
				if (num6 >= MPDKDKGDONF * NHBGGDMCNFK)
				{
					continue;
				}
				Matrix4x4 matrix4x = DOOJGLJMIMF[num6];
				Vector3 vector4 = matrix4x.MultiplyPoint(vector);
				float z = vector4.z;
				Vector2 vector5 = new Vector2(vector4.x * 0.5f + 0.5f, vector4.y * 0.5f + 0.5f);
				vector5.y = 1f - vector5.y;
				Vector2Int vector2Int = new Vector2Int((int)(vector5.x * 4096f), (int)(vector5.y * 4096f));
				Vector2Int vector2Int2 = vector2Int / 128;
				uint num7 = AAHLHKFJLCD[num6 * 1024 + vector2Int2.x + vector2Int2.y * 32];
				Vector2Int vector2Int3 = new Vector2Int(vector2Int.x % 128, vector2Int.y % 128);
				uint num8 = JGNFDDKPHJH.FKJJIBDCKGB((uint)vector2Int3.x, (uint)vector2Int3.y);
				bool flag = false;
				int num9 = 0;
				int num10 = (int)num7;
				for (int k = 0; k < 6; k++)
				{
					uint num11 = NEAOFPFFDNC[num10];
					if (k >= 5)
					{
						num9 = 1;
						float num12 = Mathf.HalfToFloat((ushort)(num11 & 0x7FFF));
						float num13 = Mathf.HalfToFloat((ushort)((num11 >> 14) & 0x3FFF));
						int num14 = vector2Int3.x % 4;
						int num15 = vector2Int3.y % 4;
						int num16 = num14 + num15 * 4;
						float num18;
						if (ONEENELAIIL)
						{
							int num17 = num16 / 2 + 1;
							num18 = Mathf.HalfToFloat((ushort)((NEAOFPFFDNC[num10 + num17] >> (1 - num16 % 2) * 16) & 0xFFFF));
						}
						else
						{
							int num19 = num16 / 4 + 1;
							num18 = (float)((NEAOFPFFDNC[num10 + num19] >> (3 - num16 % 4) * 8) & 0xFF) / 255f;
						}
						float num20 = num12 * num18 + num13 + shadowBias;
						flag = z < num20;
						break;
					}
					if ((num11 & 0x80000000u) != 0)
					{
						num9 = 2;
						float num21 = DEKHOHGFGHG.JKEAPLGFLOA((num11 & 0x3FFFFFFF) << 2);
						uint num22 = NEAOFPFFDNC[num10 + 1];
						float num23 = Mathf.HalfToFloat((ushort)((num22 >> 16) & 0xFFFF));
						float num24 = Mathf.HalfToFloat((ushort)(num22 & 0xFFFF));
						float num25 = num23 * vector4.x - num24 * vector4.y + num21 + shadowBias;
						flag = z < num25;
						break;
					}
					int num26 = (6 - k) * 2;
					int num27 = (int)(3 & (num8 >> num26));
					int num28 = 15;
					int num29 = num27 / 2;
					int num30 = (int)(NEAOFPFFDNC[num10 + num29] >> (1 - num27 % 2) * num28);
					int num31 = 32767;
					num30 &= num31;
					num10 += num30;
				}
				if (debugMode == JIGGBAPIHOL.Shadow)
				{
					Gizmos.color = (flag ? Color.black : Color.white);
				}
				else if (debugMode == JIGGBAPIHOL.NodeType)
				{
					switch (num9)
					{
					case 0:
						Gizmos.color = Color.red;
						break;
					case 1:
						Gizmos.color = Color.green;
						break;
					case 2:
						Gizmos.color = Color.blue;
						break;
					}
				}
				if (flag)
				{
					Gizmos.DrawCube(vector, new Vector3(gizmosGridSize, gizmosGridSize, gizmosGridSize));
				}
				else
				{
					Gizmos.DrawWireCube(vector, new Vector3(gizmosGridSize, gizmosGridSize, gizmosGridSize));
				}
			}
		}
	}
}
