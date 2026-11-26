using System.IO;
using Azur.Gameplay.Core.Asset;
using UnityEngine;

namespace Lens.Gameplay.Tools;

public class TilingGenerator
{
	public static int width = 8;

	public static int height = 8;

	public static int seed = 0;

	public static string path = "";

	public static float styleRatio = 0.5f;

	private static int[] gridID;

	private static Texture2D paintTexture;

	private static float RandomWithSeed(int s)
	{
		float num = Mathf.Sin((float)s * 45.1481f + 1588.1215f) * 1000f;
		return num - Mathf.Floor(num);
	}

	private static int GetGridID(int x, int y)
	{
		if (OutOfBound(x, y))
		{
			return -1;
		}
		return gridID[x + y * height];
	}

	private static void SetGridID(int x, int y, int v)
	{
		gridID[x + y * height] = v;
	}

	private static bool OutOfBound(int x, int y)
	{
		if (x >= 0 && x < width && y >= 0)
		{
			return y >= height;
		}
		return true;
	}

	public static void GenerateTiling()
	{
		gridID = new int[width * height];
		int num = width * height;
		for (int i = 0; i < width; i++)
		{
			for (int j = 0; j < height; j++)
			{
				SetGridID(i, j, 0);
			}
		}
		bool flag = true;
		int num2 = 0;
		int num3 = 0;
		int num4 = 1;
		bool[] array = new bool[8];
		bool[] array2 = new bool[8];
		paintTexture = AssetManager.Instance.NewTexture2D("TilingGenerator", width * 32, height * 32);
		float num5 = 1f - styleRatio;
		float num6 = styleRatio;
		while (num > 0)
		{
			if (flag)
			{
				int num7 = 0;
				int num8 = 0;
				int num9 = 0;
				for (int k = 0; k < width; k++)
				{
					for (int l = 0; l < height; l++)
					{
						if (GetGridID(k, l) == 0)
						{
							int num10 = 0;
							num10 += ((GetGridID(k - 1, l) != 0) ? 1 : 0);
							num10 += ((GetGridID(k + 1, l) != 0) ? 1 : 0);
							num10 += ((GetGridID(k, l + 1) != 0) ? 1 : 0);
							num10 += ((GetGridID(k, l - 1) != 0) ? 1 : 0);
							if (num10 > num9)
							{
								num9 = num10;
								num7 = k;
								num8 = l;
							}
						}
					}
				}
				int num11 = 0;
				int num12 = 0;
				for (int m = 0; m < 8; m++)
				{
					array[m] = false;
				}
				for (int n = 0; n < 8; n++)
				{
					array2[n] = false;
				}
				if (GetGridID(num7 + 1, num8) == 0)
				{
					array2[0] = true;
					num12++;
					bool num13 = GetGridID(num7 + 1, num8 + 1) == GetGridID(num7 + 2, num8 + 1) || GetGridID(num7 + 2, num8) == GetGridID(num7 + 2, num8 + 1);
					bool flag2 = GetGridID(num7 + 1, num8 - 1) == GetGridID(num7 + 2, num8 - 1) || GetGridID(num7 + 2, num8) == GetGridID(num7 + 2, num8 - 1);
					bool flag3 = GetGridID(num7, num8 + 1) == GetGridID(num7 - 1, num8 + 1) || GetGridID(num7 - 1, num8) == GetGridID(num7 - 1, num8 + 1);
					bool flag4 = GetGridID(num7 - 1, num8) == GetGridID(num7 - 1, num8 - 1) || GetGridID(num7, num8 - 1) == GetGridID(num7 - 1, num8 - 1);
					if (num13 & flag2 & flag3 & flag4)
					{
						array[0] = true;
						num11++;
					}
				}
				if (GetGridID(num7, num8 + 1) == 0)
				{
					array2[1] = true;
					num12++;
					bool num14 = GetGridID(num7 - 1, num8 + 1) == GetGridID(num7 - 1, num8 + 2) || GetGridID(num7, num8 + 2) == GetGridID(num7 - 1, num8 + 2);
					bool flag5 = GetGridID(num7 + 1, num8 + 1) == GetGridID(num7 + 1, num8 + 2) || GetGridID(num7, num8 + 2) == GetGridID(num7 + 1, num8 + 2);
					bool flag6 = GetGridID(num7 - 1, num8) == GetGridID(num7 - 1, num8 - 1) || GetGridID(num7, num8 - 1) == GetGridID(num7 - 1, num8 - 1);
					bool flag7 = GetGridID(num7 + 1, num8) == GetGridID(num7 + 1, num8 - 1) || GetGridID(num7, num8 - 1) == GetGridID(num7 + 1, num8 - 1);
					if (num14 & flag5 & flag6 & flag7)
					{
						array[1] = true;
						num11++;
					}
				}
				if (GetGridID(num7 - 1, num8) == 0)
				{
					array2[2] = true;
					num12++;
					bool num15 = GetGridID(num7 - 1, num8 + 1) == GetGridID(num7 - 2, num8 + 1) || GetGridID(num7 - 2, num8) == GetGridID(num7 - 2, num8 + 1);
					bool flag8 = GetGridID(num7 - 1, num8 - 1) == GetGridID(num7 - 2, num8 - 1) || GetGridID(num7 - 2, num8) == GetGridID(num7 - 2, num8 - 1);
					bool flag9 = GetGridID(num7, num8 + 1) == GetGridID(num7 + 1, num8 + 1) || GetGridID(num7 + 1, num8) == GetGridID(num7 + 1, num8 + 1);
					bool flag10 = GetGridID(num7 + 1, num8) == GetGridID(num7 + 1, num8 - 1) || GetGridID(num7, num8 - 1) == GetGridID(num7 + 1, num8 - 1);
					if (num15 & flag8 & flag9 & flag10)
					{
						array[2] = true;
						num11++;
					}
				}
				if (GetGridID(num7, num8 - 1) == 0)
				{
					array2[3] = true;
					num12++;
					bool num16 = GetGridID(num7 + 1, num8 - 1) == GetGridID(num7 + 1, num8 - 2) || GetGridID(num7, num8 - 2) == GetGridID(num7 + 1, num8 - 2);
					bool flag11 = GetGridID(num7 - 1, num8 - 1) == GetGridID(num7 - 1, num8 - 2) || GetGridID(num7, num8 - 2) == GetGridID(num7 - 1, num8 - 2);
					bool flag12 = GetGridID(num7, num8 + 1) == GetGridID(num7 + 1, num8 + 1) || GetGridID(num7 + 1, num8) == GetGridID(num7 + 1, num8 + 1);
					bool flag13 = GetGridID(num7, num8 + 1) == GetGridID(num7 - 1, num8 + 1) || GetGridID(num7 - 1, num8) == GetGridID(num7 - 1, num8 + 1);
					if (num16 & flag11 & flag12 & flag13)
					{
						array[3] = true;
						num11++;
					}
				}
				if (GetGridID(num7 + 2, num8) == 0 && GetGridID(num7 + 1, num8) == 0)
				{
					array2[4] = true;
					num12++;
					bool num17 = GetGridID(num7 + 2, num8 + 1) == GetGridID(num7 + 3, num8 + 1) || GetGridID(num7 + 3, num8) == GetGridID(num7 + 3, num8 + 1);
					bool flag14 = GetGridID(num7 + 2, num8 - 1) == GetGridID(num7 + 3, num8 - 1) || GetGridID(num7 + 3, num8) == GetGridID(num7 + 3, num8 - 1);
					bool flag15 = GetGridID(num7, num8 + 1) == GetGridID(num7 - 1, num8 + 1) || GetGridID(num7 - 1, num8) == GetGridID(num7 - 1, num8 + 1);
					bool flag16 = GetGridID(num7 - 1, num8) == GetGridID(num7 - 1, num8 - 1) || GetGridID(num7, num8 - 1) == GetGridID(num7 - 1, num8 - 1);
					if (num17 & flag14 & flag15 & flag16)
					{
						array[4] = true;
						num11++;
					}
				}
				if (GetGridID(num7, num8 + 2) == 0 && GetGridID(num7, num8 + 1) == 0)
				{
					array2[5] = true;
					num12++;
					bool num18 = GetGridID(num7 - 1, num8 + 2) == GetGridID(num7 - 1, num8 + 3) || GetGridID(num7, num8 + 3) == GetGridID(num7 - 1, num8 + 3);
					bool flag17 = GetGridID(num7 + 1, num8 + 2) == GetGridID(num7 + 1, num8 + 3) || GetGridID(num7, num8 + 3) == GetGridID(num7 + 1, num8 + 3);
					bool flag18 = GetGridID(num7 - 1, num8) == GetGridID(num7 - 1, num8 - 1) || GetGridID(num7, num8 - 1) == GetGridID(num7 - 1, num8 - 1);
					bool flag19 = GetGridID(num7 + 1, num8) == GetGridID(num7 + 1, num8 - 1) || GetGridID(num7, num8 - 1) == GetGridID(num7 + 1, num8 - 1);
					if (num18 & flag17 & flag18 & flag19)
					{
						array[5] = true;
						num11++;
					}
				}
				if (GetGridID(num7 - 2, num8) == 0 && GetGridID(num7 - 1, num8) == 0)
				{
					array2[6] = true;
					num12++;
					bool num19 = GetGridID(num7 - 2, num8 + 1) == GetGridID(num7 - 3, num8 + 1) || GetGridID(num7 - 3, num8) == GetGridID(num7 - 3, num8 + 1);
					bool flag20 = GetGridID(num7 - 2, num8 - 1) == GetGridID(num7 - 3, num8 - 1) || GetGridID(num7 - 3, num8) == GetGridID(num7 - 3, num8 - 1);
					bool flag21 = GetGridID(num7, num8 + 1) == GetGridID(num7 + 1, num8 + 1) || GetGridID(num7 + 1, num8) == GetGridID(num7 + 1, num8 + 1);
					bool flag22 = GetGridID(num7 + 1, num8) == GetGridID(num7 + 1, num8 - 1) || GetGridID(num7, num8 - 1) == GetGridID(num7 + 1, num8 - 1);
					if (num19 & flag20 & flag21 & flag22)
					{
						array[6] = true;
						num11++;
					}
				}
				if (GetGridID(num7, num8 - 2) == 0 && GetGridID(num7, num8 - 1) == 0)
				{
					array2[7] = true;
					num12++;
					bool num20 = GetGridID(num7 + 1, num8 - 2) == GetGridID(num7 + 1, num8 - 3) || GetGridID(num7, num8 - 3) == GetGridID(num7 + 1, num8 - 3);
					bool flag23 = GetGridID(num7 - 1, num8 - 2) == GetGridID(num7 - 1, num8 - 3) || GetGridID(num7, num8 - 3) == GetGridID(num7 - 1, num8 - 3);
					bool flag24 = GetGridID(num7, num8 + 1) == GetGridID(num7 + 1, num8 + 1) || GetGridID(num7 + 1, num8) == GetGridID(num7 + 1, num8 + 1);
					bool flag25 = GetGridID(num7, num8 + 1) == GetGridID(num7 - 1, num8 + 1) || GetGridID(num7 - 1, num8) == GetGridID(num7 - 1, num8 + 1);
					if (num20 & flag23 & flag24 & flag25)
					{
						array[7] = true;
						num11++;
					}
				}
				if (num11 > 0)
				{
					float num21 = 0f;
					for (int num22 = 0; num22 < 8; num22++)
					{
						if (array[num22])
						{
							float num23 = ((num22 > 3) ? num6 : num5);
							num21 += num23;
						}
					}
					float num24 = RandomWithSeed(seed + num4 * 2) * num21;
					num21 = 0f;
					int num25 = 0;
					for (int num26 = 0; num26 < 8; num26++)
					{
						if (array[num26])
						{
							float num27 = ((num26 > 3) ? num6 : num5);
							num21 += num27;
							if (num21 >= num24)
							{
								num25 = num26;
								break;
							}
						}
					}
					SetGridID(num7, num8, num4);
					if (num25 == 0)
					{
						SetGridID(num7 + 1, num8, num4);
						num2 = num7 + 1;
						num3 = num8;
					}
					if (num25 == 1)
					{
						SetGridID(num7, num8 + 1, num4);
						num2 = num7;
						num3 = num8 + 1;
					}
					if (num25 == 2)
					{
						SetGridID(num7 - 1, num8, num4);
						num2 = num7 - 1;
						num3 = num8;
					}
					if (num25 == 3)
					{
						SetGridID(num7, num8 - 1, num4);
						num2 = num7;
						num3 = num8 - 1;
					}
					if (num25 == 4)
					{
						SetGridID(num7 + 1, num8, num4);
						SetGridID(num7 + 2, num8, num4);
						num2 = num7 + 2;
						num3 = num8;
					}
					if (num25 == 5)
					{
						SetGridID(num7, num8 + 1, num4);
						SetGridID(num7, num8 + 2, num4);
						num2 = num7;
						num3 = num8 + 2;
					}
					if (num25 == 6)
					{
						SetGridID(num7 - 1, num8, num4);
						SetGridID(num7 - 2, num8, num4);
						num2 = num7 - 2;
						num3 = num8;
					}
					if (num25 == 7)
					{
						SetGridID(num7, num8 - 1, num4);
						SetGridID(num7, num8 - 2, num4);
						num2 = num7;
						num3 = num8 - 2;
					}
					num4++;
					num = ((num25 > 3) ? (num - 3) : (num - 2));
					if ((GetGridID(num2 + 1, num3) == 0 && GetGridID(num2 + 2, num3) == 0) || (GetGridID(num2 - 1, num3) == 0 && GetGridID(num2 - 2, num3) == 0) || (GetGridID(num2, num3 + 1) == 0 && GetGridID(num2, num3 + 2) == 0) || (GetGridID(num2, num3 - 1) == 0 && GetGridID(num2, num3 - 2) == 0))
					{
						flag = false;
					}
				}
				else if (num12 > 0)
				{
					float num28 = 0f;
					for (int num29 = 0; num29 < 4; num29++)
					{
						if (array2[num29])
						{
							num28++;
						}
					}
					float num30 = RandomWithSeed(seed + 500 + num4 * 2) * num28;
					num28 = 0f;
					int num31 = 0;
					for (int num32 = 0; num32 < 4; num32++)
					{
						if (array2[num32])
						{
							num28++;
							if (num28 >= num30)
							{
								num31 = num32;
								break;
							}
						}
					}
					SetGridID(num7, num8, num4);
					if (num31 == 0)
					{
						SetGridID(num7 + 1, num8, num4);
						num2 = num7 + 1;
						num3 = num8;
					}
					if (num31 == 1)
					{
						SetGridID(num7, num8 + 1, num4);
						num2 = num7;
						num3 = num8 + 1;
					}
					if (num31 == 2)
					{
						SetGridID(num7 - 1, num8, num4);
						num2 = num7 - 1;
						num3 = num8;
					}
					if (num31 == 3)
					{
						SetGridID(num7, num8 - 1, num4);
						num2 = num7;
						num3 = num8 - 1;
					}
					flag = true;
					num4++;
					num -= 2;
				}
				else
				{
					SetGridID(num7, num8, num4);
					num--;
					num4++;
					flag = true;
				}
				continue;
			}
			int num33 = 0;
			for (int num34 = 0; num34 < 8; num34++)
			{
				array[num34] = false;
			}
			if (GetGridID(num2 + 1, num3) == 0 && GetGridID(num2 + 2, num3) == 0)
			{
				bool num35 = GetGridID(num2 + 2, num3 + 1) == GetGridID(num2 + 3, num3 + 1) || GetGridID(num2 + 3, num3) == GetGridID(num2 + 3, num3 + 1);
				bool flag26 = GetGridID(num2 + 2, num3 - 1) == GetGridID(num2 + 3, num3 - 1) || GetGridID(num2 + 3, num3) == GetGridID(num2 + 3, num3 - 1);
				bool flag27 = GetGridID(num2 + 1, num3 + 1) == GetGridID(num2, num3 + 1) || GetGridID(num2, num3) == GetGridID(num2, num3 + 1);
				bool flag28 = GetGridID(num2, num3) == GetGridID(num2, num3 - 1) || GetGridID(num2 + 1, num3 - 1) == GetGridID(num2, num3 - 1);
				if (num35 & flag26 & flag27 & flag28)
				{
					array[0] = true;
					num33++;
				}
			}
			if (GetGridID(num2, num3 + 1) == 0 && GetGridID(num2, num3 + 2) == 0)
			{
				bool num36 = GetGridID(num2 - 1, num3 + 2) == GetGridID(num2 - 1, num3 + 3) || GetGridID(num2, num3 + 3) == GetGridID(num2 - 1, num3 + 3);
				bool flag29 = GetGridID(num2 + 1, num3 + 2) == GetGridID(num2 + 1, num3 + 3) || GetGridID(num2, num3 + 3) == GetGridID(num2 + 1, num3 + 3);
				bool flag30 = GetGridID(num2 - 1, num3 + 1) == GetGridID(num2 - 1, num3) || GetGridID(num2, num3) == GetGridID(num2 - 1, num3);
				bool flag31 = GetGridID(num2 + 1, num3 + 1) == GetGridID(num2 + 1, num3) || GetGridID(num2, num3) == GetGridID(num2 + 1, num3);
				if (num36 & flag29 & flag30 & flag31)
				{
					array[1] = true;
					num33++;
				}
			}
			if (GetGridID(num2 - 1, num3) == 0 && GetGridID(num2 - 2, num3) == 0)
			{
				bool num37 = GetGridID(num2 - 2, num3 + 1) == GetGridID(num2 - 3, num3 + 1) || GetGridID(num2 - 3, num3) == GetGridID(num2 - 3, num3 + 1);
				bool flag32 = GetGridID(num2 - 2, num3 - 1) == GetGridID(num2 - 3, num3 - 1) || GetGridID(num2 - 3, num3) == GetGridID(num2 - 3, num3 - 1);
				bool flag33 = GetGridID(num2 - 1, num3 + 1) == GetGridID(num2, num3 + 1) || GetGridID(num2, num3) == GetGridID(num2, num3 + 1);
				bool flag34 = GetGridID(num2, num3) == GetGridID(num2, num3 - 1) || GetGridID(num2 - 1, num3 - 1) == GetGridID(num2, num3 - 1);
				if (num37 & flag32 & flag33 & flag34)
				{
					array[2] = true;
					num33++;
				}
			}
			if (GetGridID(num2, num3 - 1) == 0 && GetGridID(num2, num3 - 2) == 0)
			{
				bool num38 = GetGridID(num2 + 1, num3 - 2) == GetGridID(num2 + 1, num3 - 3) || GetGridID(num2, num3 - 3) == GetGridID(num2 + 1, num3 - 3);
				bool flag35 = GetGridID(num2 - 1, num3 - 2) == GetGridID(num2 - 1, num3 - 3) || GetGridID(num2, num3 - 3) == GetGridID(num2 - 1, num3 - 3);
				bool flag36 = GetGridID(num2, num3) == GetGridID(num2 + 1, num3) || GetGridID(num2 + 1, num3 - 1) == GetGridID(num2 + 1, num3);
				bool flag37 = GetGridID(num2, num3) == GetGridID(num2 - 1, num3) || GetGridID(num2 - 1, num3 - 1) == GetGridID(num2 - 1, num3);
				if (num38 & flag35 & flag36 & flag37)
				{
					array[3] = true;
					num33++;
				}
			}
			if (GetGridID(num2 + 1, num3) == 0 && GetGridID(num2 + 2, num3) == 0 && GetGridID(num2 + 3, num3) == 0)
			{
				bool num39 = GetGridID(num2 + 3, num3 + 1) == GetGridID(num2 + 4, num3 + 1) || GetGridID(num2 + 4, num3) == GetGridID(num2 + 4, num3 + 1);
				bool flag38 = GetGridID(num2 + 3, num3 - 1) == GetGridID(num2 + 4, num3 - 1) || GetGridID(num2 + 4, num3) == GetGridID(num2 + 4, num3 - 1);
				bool flag39 = GetGridID(num2 + 1, num3 + 1) == GetGridID(num2, num3 + 1) || GetGridID(num2, num3) == GetGridID(num2, num3 + 1);
				bool flag40 = GetGridID(num2, num3) == GetGridID(num2, num3 - 1) || GetGridID(num2 + 1, num3 - 1) == GetGridID(num2, num3 - 1);
				if (num39 & flag38 & flag39 & flag40)
				{
					array[4] = true;
					num33++;
				}
			}
			if (GetGridID(num2, num3 + 1) == 0 && GetGridID(num2, num3 + 2) == 0 && GetGridID(num2, num3 + 3) == 0)
			{
				bool num40 = GetGridID(num2 - 1, num3 + 3) == GetGridID(num2 - 1, num3 + 4) || GetGridID(num2, num3 + 4) == GetGridID(num2 - 1, num3 + 4);
				bool flag41 = GetGridID(num2 + 1, num3 + 3) == GetGridID(num2 + 1, num3 + 4) || GetGridID(num2, num3 + 4) == GetGridID(num2 + 1, num3 + 4);
				bool flag42 = GetGridID(num2 - 1, num3 + 1) == GetGridID(num2 - 1, num3) || GetGridID(num2, num3) == GetGridID(num2 - 1, num3);
				bool flag43 = GetGridID(num2 + 1, num3 + 1) == GetGridID(num2 + 1, num3) || GetGridID(num2, num3) == GetGridID(num2 + 1, num3);
				if (num40 & flag41 & flag42 & flag43)
				{
					array[5] = true;
					num33++;
				}
			}
			if (GetGridID(num2 - 1, num3) == 0 && GetGridID(num2 - 2, num3) == 0 && GetGridID(num2 - 3, num3) == 0)
			{
				bool num41 = GetGridID(num2 - 3, num3 + 1) == GetGridID(num2 - 4, num3 + 1) || GetGridID(num2 - 4, num3) == GetGridID(num2 - 4, num3 + 1);
				bool flag44 = GetGridID(num2 - 3, num3 - 1) == GetGridID(num2 - 4, num3 - 1) || GetGridID(num2 - 4, num3) == GetGridID(num2 - 4, num3 - 1);
				bool flag45 = GetGridID(num2 - 1, num3 + 1) == GetGridID(num2, num3 + 1) || GetGridID(num2, num3) == GetGridID(num2, num3 + 1);
				bool flag46 = GetGridID(num2, num3) == GetGridID(num2, num3 - 1) || GetGridID(num2 - 1, num3 - 1) == GetGridID(num2, num3 - 1);
				if (num41 & flag44 & flag45 & flag46)
				{
					array[6] = true;
					num33++;
				}
			}
			if (GetGridID(num2, num3 - 1) == 0 && GetGridID(num2, num3 - 2) == 0 && GetGridID(num2, num3 - 3) == 0)
			{
				bool num42 = GetGridID(num2 + 1, num3 - 3) == GetGridID(num2 + 1, num3 - 4) || GetGridID(num2, num3 - 4) == GetGridID(num2 + 1, num3 - 4);
				bool flag47 = GetGridID(num2 - 1, num3 - 3) == GetGridID(num2 - 1, num3 - 4) || GetGridID(num2, num3 - 4) == GetGridID(num2 - 1, num3 - 4);
				bool flag48 = GetGridID(num2, num3) == GetGridID(num2 + 1, num3) || GetGridID(num2 + 1, num3 - 1) == GetGridID(num2 + 1, num3);
				bool flag49 = GetGridID(num2, num3) == GetGridID(num2 - 1, num3) || GetGridID(num2 - 1, num3 - 1) == GetGridID(num2 - 1, num3);
				if (num42 & flag47 & flag48 & flag49)
				{
					array[7] = true;
					num33++;
				}
			}
			if (num33 > 0)
			{
				float num43 = 0f;
				for (int num44 = 0; num44 < 8; num44++)
				{
					if (array[num44])
					{
						float num45 = ((num44 > 3) ? num6 : num5);
						num43 += num45;
					}
				}
				float num46 = RandomWithSeed(seed + num4 * 2) * num43;
				num43 = 0f;
				int num47 = 0;
				for (int num48 = 0; num48 < 8; num48++)
				{
					if (array[num48])
					{
						float num49 = ((num48 > 3) ? num6 : num5);
						num43 += num49;
						if (num43 >= num46)
						{
							num47 = num48;
							break;
						}
					}
				}
				if (num47 == 0)
				{
					SetGridID(num2 + 1, num3, num4);
					SetGridID(num2 + 2, num3, num4);
					num2 += 2;
					num3 = num3;
				}
				if (num47 == 1)
				{
					SetGridID(num2, num3 + 1, num4);
					SetGridID(num2, num3 + 2, num4);
					num2 = num2;
					num3 += 2;
				}
				if (num47 == 2)
				{
					SetGridID(num2 - 1, num3, num4);
					SetGridID(num2 - 2, num3, num4);
					num2 -= 2;
					num3 = num3;
				}
				if (num47 == 3)
				{
					SetGridID(num2, num3 - 1, num4);
					SetGridID(num2, num3 - 2, num4);
					num2 = num2;
					num3 -= 2;
				}
				if (num47 == 4)
				{
					SetGridID(num2 + 1, num3, num4);
					SetGridID(num2 + 2, num3, num4);
					SetGridID(num2 + 3, num3, num4);
					num2 += 3;
					num3 = num3;
				}
				if (num47 == 5)
				{
					SetGridID(num2, num3 + 1, num4);
					SetGridID(num2, num3 + 2, num4);
					SetGridID(num2, num3 + 3, num4);
					num2 = num2;
					num3 += 3;
				}
				if (num47 == 6)
				{
					SetGridID(num2 - 1, num3, num4);
					SetGridID(num2 - 2, num3, num4);
					SetGridID(num2 - 3, num3, num4);
					num2 -= 3;
					num3 = num3;
				}
				if (num47 == 7)
				{
					SetGridID(num2, num3 - 1, num4);
					SetGridID(num2, num3 - 2, num4);
					SetGridID(num2, num3 - 3, num4);
					num2 = num2;
					num3 -= 3;
				}
				num4++;
				num = ((num47 > 3) ? (num - 3) : (num - 2));
				if ((GetGridID(num2 + 1, num3) == 0 && GetGridID(num2 + 2, num3) == 0) || (GetGridID(num2 - 1, num3) == 0 && GetGridID(num2 - 2, num3) == 0) || (GetGridID(num2, num3 + 1) == 0 && GetGridID(num2, num3 + 2) == 0) || (GetGridID(num2, num3 - 1) == 0 && GetGridID(num2, num3 - 2) == 0))
				{
					flag = false;
				}
			}
			else
			{
				flag = true;
			}
		}
		for (int num50 = 0; num50 < paintTexture.width; num50++)
		{
			for (int num51 = 0; num51 < paintTexture.height; num51++)
			{
				int x = num50 / 32;
				int y = num51 / 32;
				float num52 = RandomWithSeed(GetGridID(x, y));
				paintTexture.SetPixel(num50, num51, new Color(num52, num52, num52));
			}
		}
		paintTexture.Apply();
		byte[] bytes = paintTexture.EncodeToPNG();
		Debug.Log(path);
		File.WriteAllBytes(path + "/output.png", bytes);
		AssetManager.Instance.DestroyNewAsset(paintTexture);
	}
}
