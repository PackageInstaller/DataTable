using System.Collections.Generic;
using System.Text;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class RealTimePetCatchDebugGUI : MonoBehaviour
{
	private bool m_hasTarget;

	private Vector3 m_targetWorldPos;

	private int m_targetEntityId;

	private float m_successRate;

	private string m_resultText = "";

	private float m_resultShowTime;

	private const float RESULT_DISPLAY_DURATION = 2f;

	private List<BagManager.CapturePetBallInfo> m_ballList = new List<BagManager.CapturePetBallInfo>();

	private int m_selectedBallIndex = -1;

	private int[] m_lensItemIds = new int[0];

	private int m_selectedLensIndex = -1;

	private int m_availableLensCount;

	private bool m_lensActive;

	private int m_currentLensItemId;

	private float[] m_catchRateInfos;

	private float m_localTotalRate = -1f;

	private float m_serverTotalRate = -1f;

	private string m_paramDebugText = "";

	private bool m_hasScanData;

	private uint m_scanGrade;

	private uint m_scanGeneSize;

	private uint m_scanRank;

	private readonly List<string> m_scanComprehensions = new List<string>();

	private Texture2D m_whiteTex;

	private GUIStyle m_labelStyle;

	private GUIStyle m_targetLabelStyle;

	private void Awake()
	{
		m_whiteTex = Texture2D.whiteTexture;
	}

	public void SetTarget(bool hasTarget, Vector3 worldPos, int entityId, float successRate = 0f)
	{
		m_hasTarget = hasTarget;
		m_targetWorldPos = worldPos;
		m_targetEntityId = entityId;
		m_successRate = successRate;
		if (!hasTarget)
		{
			m_hasScanData = false;
			m_scanComprehensions.Clear();
		}
	}

	public void ShowResult(string text)
	{
		m_resultText = text;
		m_resultShowTime = Time.realtimeSinceStartup;
	}

	public void SetBallList(List<BagManager.CapturePetBallInfo> ballList, int selectedIndex)
	{
		m_ballList = ballList ?? new List<BagManager.CapturePetBallInfo>();
		m_selectedBallIndex = selectedIndex;
	}

	public void SetLensList(int[] lensItemIds, int selectedIndex, int availableCount)
	{
		m_lensItemIds = lensItemIds ?? new int[0];
		m_selectedLensIndex = selectedIndex;
		m_availableLensCount = availableCount;
	}

	public void SetLensState(bool active, int currentLensItemId)
	{
		m_lensActive = active;
		m_currentLensItemId = currentLensItemId;
	}

	public void SetCatchRateInfos(float[] infos)
	{
		m_catchRateInfos = infos;
	}

	public void SetRateSourceInfo(float localRate, float serverRate)
	{
		m_localTotalRate = localRate;
		m_serverTotalRate = serverRate;
	}

	public void SetParamDebugInfo(string text)
	{
		m_paramDebugText = text ?? "";
	}

	public void SetScanPetInfo(CatchPetInfo pet)
	{
		if (pet == null)
		{
			m_hasScanData = false;
			m_scanComprehensions.Clear();
			return;
		}
		m_hasScanData = true;
		m_scanGrade = pet.grade;
		m_scanGeneSize = pet.geneSize;
		m_scanRank = pet.rank;
		m_scanComprehensions.Clear();
		if (pet.comprehensions == null)
		{
			return;
		}
		foreach (Comprehension comprehension in pet.comprehensions)
		{
			m_scanComprehensions.Add($"{comprehension.attrId}:{comprehension.value}(L{comprehension.level})");
		}
	}

	private void OnGUI()
	{
		InitStyles();
		DrawCrosshair();
		DrawTargetMarker();
		DrawSuccessRate();
		DrawResultText();
		DrawStateInfo();
	}

	private void InitStyles()
	{
		if (m_labelStyle == null)
		{
			m_labelStyle = new GUIStyle(GUI.skin.label)
			{
				alignment = TextAnchor.MiddleCenter,
				fontSize = 14,
				normal = 
				{
					textColor = Color.white
				}
			};
		}
		if (m_targetLabelStyle == null)
		{
			m_targetLabelStyle = new GUIStyle(GUI.skin.label)
			{
				alignment = TextAnchor.MiddleCenter,
				fontSize = 12,
				fontStyle = FontStyle.Bold,
				normal = 
				{
					textColor = Color.yellow
				}
			};
		}
	}

	private void DrawCrosshair()
	{
		float num = (float)Screen.width * 0.5f;
		float num2 = (float)Screen.height * 0.5f;
		float num3 = 20f;
		float num4 = 4f;
		float num5 = 5f;
		float num6 = 3f;
		GUI.color = Color.black;
		GUI.DrawTexture(new Rect(num - num3 - num5, num2 - num4 * 0.5f, num3, num4), m_whiteTex);
		GUI.DrawTexture(new Rect(num - num4 * 0.5f, num2 - num3 - num5, num4, num3), m_whiteTex);
		GUI.color = Color.white;
		GUI.DrawTexture(new Rect(num - 17f, num2 - 13f, num6, num6), m_whiteTex);
		GUI.DrawTexture(new Rect(num - 13f, num2 - 17f, num6, num6), m_whiteTex);
		GUI.color = Color.white;
		GUI.DrawTexture(new Rect(num + num5, num2 - num4 * 0.5f, num3, num4), m_whiteTex);
		GUI.DrawTexture(new Rect(num - num4 * 0.5f, num2 + num5, num4, num3), m_whiteTex);
		GUI.DrawTexture(new Rect(num - 2f, num2 - 2f, 4f, 4f), m_whiteTex);
		GUI.color = Color.black;
		GUI.DrawTexture(new Rect(num + 17f, num2 + 13f, num6, num6), m_whiteTex);
		GUI.DrawTexture(new Rect(num + 13f, num2 + 17f, num6, num6), m_whiteTex);
		GUI.color = Color.white;
	}

	private void DrawTargetMarker()
	{
		if (!m_hasTarget)
		{
			return;
		}
		Camera main = Camera.main;
		if (!(main == null))
		{
			Vector3 vector = main.WorldToScreenPoint(m_targetWorldPos);
			if (!(vector.z <= 0f))
			{
				float x = vector.x;
				float num = (float)Screen.height - vector.y;
				float num2 = 12f;
				GUI.color = Color.yellow;
				DrawLine(new Vector2(x, num - num2), new Vector2(x + num2, num), 2f);
				DrawLine(new Vector2(x + num2, num), new Vector2(x, num + num2), 2f);
				DrawLine(new Vector2(x, num + num2), new Vector2(x - num2, num), 2f);
				DrawLine(new Vector2(x - num2, num), new Vector2(x, num - num2), 2f);
				string text = ((m_targetEntityId > 0) ? $"[Target:{m_targetEntityId}]" : "[Target]");
				GUI.Label(new Rect(x - 50f, num - num2 - 20f, 100f, 20f), text, m_targetLabelStyle);
				GUI.color = Color.white;
			}
		}
	}

	private void DrawLine(Vector2 from, Vector2 to, float width)
	{
		Vector2 vector = to - from;
		float magnitude = vector.magnitude;
		if (!(magnitude < 0.01f))
		{
			float angle = Mathf.Atan2(vector.y, vector.x) * 57.29578f;
			Vector2 pivotPoint = new Vector2(from.x, from.y);
			Matrix4x4 matrix = GUI.matrix;
			GUIUtility.RotateAroundPivot(angle, pivotPoint);
			GUI.DrawTexture(new Rect(from.x, from.y - width * 0.5f, magnitude, width), m_whiteTex);
			GUI.matrix = matrix;
		}
	}

	private void DrawSuccessRate()
	{
		if (!m_hasTarget || m_successRate <= 0f)
		{
			return;
		}
		float num = (float)Screen.width * 0.5f;
		float num2 = (float)Screen.height * 0.5f + 30f;
		BattleConfigData data = BattleConfigManager.Data;
		Color color;
		if (m_successRate < (float)data.catchYellowColor)
		{
			color = Color.red;
		}
		else
		{
			color = ((!(m_successRate >= (float)data.catchYellowColor) || !(m_successRate < (float)data.catchGreenColor)) ? Color.green : Color.yellow);
		}
		string arg;
		if (m_successRate == 100f)
		{
			arg = $"{m_successRate}%";
		}
		else
		{
			arg = ((!(m_successRate >= 1f)) ? $"{m_successRate:F2}%" : $"{m_successRate:F1}%");
		}
		GUI.color = color;
		GUI.Label(new Rect(num - 200f, num2, 400f, 20f), $"成功率: {arg}", m_labelStyle);
		num2 += 20f;
		GUI.color = Color.white;
		if (m_serverTotalRate >= 0f)
		{
			GUI.color = new Color(0.4f, 0.8f, 1f, 0.95f);
			GUI.Label(new Rect(num - 200f, num2, 400f, 20f), $"HUD显示: 服务器 {m_serverTotalRate:F2}% | 本地公式 {m_localTotalRate:F2}%", m_labelStyle);
			num2 += 20f;
			GUI.color = Color.white;
		}
		else if (m_localTotalRate >= 0f)
		{
			GUI.color = new Color(1f, 0.6f, 0.2f, 0.95f);
			GUI.Label(new Rect(num - 200f, num2, 400f, 20f), $"HUD显示: 本地公式 {m_localTotalRate:F2}% (服务器未回包)", m_labelStyle);
			num2 += 20f;
			GUI.color = Color.white;
		}
		if (!string.IsNullOrEmpty(m_paramDebugText))
		{
			GUI.color = new Color(1f, 1f, 0.5f, 0.95f);
			GUI.Label(new Rect(num - 400f, num2, 800f, 20f), m_paramDebugText, m_labelStyle);
			num2 += 20f;
			GUI.color = Color.white;
		}
		if (m_hasScanData)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("[扫描] 品质:{0} | 基因:{1} | 稀有度:{2}", m_scanGrade, m_scanGeneSize, m_scanRank);
			if (m_scanComprehensions.Count > 0)
			{
				stringBuilder.Append(" | ");
				stringBuilder.Append(string.Join(" | ", m_scanComprehensions));
			}
			GUI.color = Color.cyan;
			GUI.Label(new Rect(num - 200f, num2, 400f, 20f), stringBuilder.ToString(), m_labelStyle);
			num2 += 20f;
			GUI.color = Color.white;
		}
		if (m_catchRateInfos != null && m_catchRateInfos.Length >= 8)
		{
			string text = $"连结卡{m_catchRateInfos[1]:F1}% | HP{m_catchRateInfos[2]:F1}% | 调研{m_catchRateInfos[3]:F1}% | 料理{m_catchRateInfos[4]:F1}% | 等级{m_catchRateInfos[6]:F1}% | 保底{m_catchRateInfos[7]:F1}%";
			GUI.color = new Color(0.8f, 0.8f, 0.8f, 0.9f);
			GUI.Label(new Rect(num - 300f, num2, 600f, 40f), text, m_labelStyle);
			GUI.color = Color.white;
		}
	}

	private void DrawResultText()
	{
		if (!string.IsNullOrEmpty(m_resultText))
		{
			float num = Time.realtimeSinceStartup - m_resultShowTime;
			if (num > 2f)
			{
				m_resultText = "";
				return;
			}
			float a = 1f - num / 2f;
			GUI.color = new Color(1f, 1f, 0f, a);
			float num2 = (float)Screen.width * 0.5f;
			float num3 = (float)Screen.height * 0.5f;
			GUI.Label(new Rect(num2 - 100f, num3 + 40f, 200f, 24f), m_resultText, m_labelStyle);
			GUI.color = Color.white;
		}
	}

	private void DrawStateInfo()
	{
		float num = 10f;
		GUI.color = new Color(0f, 1f, 0f, 0.8f);
		string text = "[RealTime PetCatch] 左键射击 | G键退出 | 1-5切换连结卡 | Q/E切换透镜 | R使用透镜";
		GUI.Label(text: (!m_hasTarget) ? (text + "\n准星未命中目标") : (text + $"\n准星命中: EntityId={m_targetEntityId}"), position: new Rect(10f, num, 500f, 40f));
		num += 45f;
		if (m_ballList.Count > 0)
		{
			GUI.Label(new Rect(10f, num, 400f, 20f), "--- 连结卡列表 ---");
			num += 22f;
			for (int i = 0; i < m_ballList.Count && i < 5; i++)
			{
				BagManager.CapturePetBallInfo capturePetBallInfo = m_ballList.get_Item(i);
				string text2 = ((i == m_selectedBallIndex) ? ">> " : "   ");
				string text3 = $"{text2}[{i + 1}] {capturePetBallInfo.name} x{capturePetBallInfo.num}";
				GUI.Label(new Rect(10f, num, 400f, 20f), text3);
				num += 22f;
			}
		}
		else
		{
			GUI.Label(new Rect(10f, num, 400f, 20f), "<color=red>背包中无可用连结卡</color>");
			num += 22f;
		}
		num += 5f;
		if (m_lensItemIds.Length != 0)
		{
			GUI.Label(new Rect(10f, num, 400f, 20f), "--- 透镜列表 ---");
			num += 22f;
			for (int j = 0; j < m_lensItemIds.Length; j++)
			{
				int num2 = m_lensItemIds[j];
				int num3 = AzurWorld.BagMgr?.getItemNumByItemId(num2) ?? 0;
				bool flag = j == m_selectedLensIndex;
				bool flag2 = num3 > 0;
				string text4 = (flag ? ">> " : "   ");
				string lensName = GetLensName(num2);
				string text5 = (flag2 ? $"x{num3}" : "<color=red>已耗尽</color>");
				string text6 = ((flag && m_lensActive) ? " [激活]" : "");
				string text7 = $"{text4}[{j + 1}] {lensName} {text5}{text6}";
				GUI.Label(new Rect(10f, num, 400f, 20f), text7);
				num += 22f;
			}
		}
		else
		{
			GUI.Label(new Rect(10f, num, 400f, 20f), "<color=red>无可用透镜</color>");
		}
		GUI.color = Color.white;
	}

	private string GetLensName(int lensItemId)
	{
		TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(lensItemId);
		if (data.id <= 0)
		{
			return $"Lens_{lensItemId}";
		}
		if (data.name == null)
		{
			return $"Lens_{lensItemId}";
		}
		return data.name.value;
	}
}
