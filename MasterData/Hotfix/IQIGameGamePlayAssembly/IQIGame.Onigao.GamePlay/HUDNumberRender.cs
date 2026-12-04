using System;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using UnityEngine;
using UnityEngine.Rendering;

namespace IQIGame.Onigao.GamePlay;

public class HUDNumberRender
{
	private static HUDNumberRender s_pHUDNumberRenderIns;

	private bool m_bAddCommandBuffer;

	private HUDNumberEntry m_aInvalid;

	private HUDNumberEntry m_ValidList;

	private BetterList<int> m_tempNumb = new BetterList<int>();

	private HUDRender mMeshRender;

	private bool m_bMeshDirty;

	private bool m_bCaleScreenScale;

	private float m_fScreenScaleX = 1f;

	private float m_fScreenScaleY = 1f;

	private bool m_enableNumber = true;

	private bool m_oldEnableNumber = true;

	private float m_scaleValue = 1f;

	private bool m_notSamePos;

	private Camera m_oldCamera;

	private CommandBuffer s_cmdBuffer = new CommandBuffer();

	private ResLoader mResLoader;

	private Action m_updateHandle;

	private bool m_bPuase;

	private float m_currentDuration;

	public static HUDNumberRender Instance
	{
		get
		{
			if (s_pHUDNumberRenderIns == null)
			{
				s_pHUDNumberRenderIns = new HUDNumberRender();
			}
			return s_pHUDNumberRenderIns;
		}
	}

	private float m_fDurationTime => HUDGlobal.hudNumberDuration;

	private HUDRender m_MeshRender
	{
		get
		{
			if (mMeshRender == null)
			{
				mMeshRender = new HUDRender();
				mMeshRender.Initialize();
			}
			return mMeshRender;
		}
	}

	public CommandBuffer GetCmdBuffer()
	{
		return s_cmdBuffer;
	}

	private HUDNumberRender()
	{
		m_updateHandle = () =>
		{
			UpdateLogic(Time.deltaTime);
		};
		HUDRenderPassFeature.GetCmdBuffer = GetCmdBuffer;
	}

	public void Initialize(string hudConfigPath, Camera mainCamera = null)
	{
		HUDGlobal.InitHUDSetting(hudConfigPath);
		if (mainCamera != null)
		{
			HUDGlobal.BindHUDMainCamera(mainCamera);
		}
		if (mResLoader == null)
		{
			mResLoader = ResLoader.Create();
		}
		Sprite sprite = mResLoader.LoadABAsset<Sprite>(PathConstant.GetAtlasSpritePath("HUD/Red", "Red_0"));
		if (mResLoader != null)
		{
			if ((bool)sprite)
			{
				HUDGlobal.BindNumberTexture(sprite.texture);
			}
			HUDGlobal.AddLateUpdate(m_updateHandle);
		}
	}

	public void Dispose()
	{
		if (mResLoader != null)
		{
			ResLoader resLoader = mResLoader;
			mResLoader = null;
			resLoader.Put2Pool();
		}
		HUDGlobal.BindNumberTexture(null);
		HUDGlobal.RemoveLateUpate(m_updateHandle);
		while (m_ValidList != null)
		{
			HUDNumberEntry validList = m_ValidList;
			m_ValidList = m_ValidList.m_pNext;
			OnErase(validList);
		}
		ReleaseCmmmandBuffer();
		m_MeshRender.Release();
	}

	public void OnLeaveGame()
	{
		Dispose();
	}

	private void ReleaseCmmmandBuffer()
	{
		if (m_bAddCommandBuffer)
		{
			m_bAddCommandBuffer = false;
			s_cmdBuffer.Clear();
		}
	}

	private void CleanCurrentNumber()
	{
		while (m_ValidList != null)
		{
			HUDNumberEntry validList = m_ValidList;
			m_ValidList = m_ValidList.m_pNext;
			validList.m_pNext = null;
			OnErase(validList);
		}
		m_bMeshDirty = true;
	}

	private HUDNumberEntry QueryHudNumber(int nType)
	{
		HUDNumberEntry hUDNumberEntry = m_aInvalid;
		if (hUDNumberEntry != null)
		{
			m_aInvalid = hUDNumberEntry.m_pNext;
			hUDNumberEntry.m_pNext = null;
		}
		if (hUDNumberEntry == null)
		{
			hUDNumberEntry = new HUDNumberEntry();
			hUDNumberEntry.m_nType = nType;
		}
		return hUDNumberEntry;
	}

	private void ReleaseHudNumber(HUDNumberEntry pNode)
	{
		if (pNode != null)
		{
			pNode.m_pNext = m_aInvalid;
			m_aInvalid = pNode;
		}
	}

	private void PlayAnimation(HUDNumberEntry pNode, bool bFirst)
	{
		if (!pNode.m_bStop)
		{
			int nType = pNode.m_nType;
			HUDUtil.PlayAnimation(pNode, bFirst, HUDGlobal.hudNumSetting[nType], m_bPuase, HUDGlobal.numScaleBase, m_currentDuration, m_fScreenScaleX, m_fScreenScaleY, m_fDurationTime);
		}
	}

	private void OnPush(HUDNumberEntry pNode)
	{
		Texture texture = ((pNode.texture != null) ? pNode.texture : HUDGlobal.numTexture);
		if (!(texture == null))
		{
			HUDMesh hUDMesh = m_MeshRender.QueryMesh(texture);
			for (int i = 0; i < pNode.m_aSprite.size; i++)
			{
				pNode.m_aSprite.get_Item(i).hudMesh = hUDMesh;
				hUDMesh.PushHUDVertex(pNode.m_aSprite.get_Item(i));
			}
		}
	}

	private void OnErase(HUDNumberEntry pNode)
	{
		pNode.reset();
		ReleaseHudNumber(pNode);
	}

	private void FillMeshRender()
	{
		m_MeshRender.FillMesh();
		if (m_MeshRender.m_bMeshDirty)
		{
			m_bMeshDirty = true;
		}
		if (!m_bMeshDirty)
		{
			Camera hUDMainCamera = HUDGlobal.GetHUDMainCamera();
			if (hUDMainCamera != m_oldCamera)
			{
				m_oldCamera = hUDMainCamera;
				m_bMeshDirty = true;
			}
		}
		if (!m_bMeshDirty)
		{
			return;
		}
		m_bMeshDirty = false;
		Camera hUDMainCamera2 = HUDGlobal.GetHUDMainCamera();
		s_cmdBuffer.Clear();
		if (!(hUDMainCamera2 == null) && m_enableNumber)
		{
			m_MeshRender.RenderTo(s_cmdBuffer);
			if (s_cmdBuffer.sizeInBytes > 0 && hUDMainCamera2 != null)
			{
				m_bAddCommandBuffer = true;
			}
		}
	}

	private void CaleScreenScale()
	{
		m_bCaleScreenScale = true;
		m_fScreenScaleX = 1f;
		m_fScreenScaleY = 1f;
		m_fScreenScaleX *= HUDMesh.s_fNumberScale;
		m_fScreenScaleY *= HUDMesh.s_fNumberScale;
	}

	private void UpdateLogic(float delta)
	{
		CaleScreenScale();
		HUDNumberEntry hUDNumberEntry = m_ValidList;
		HUDNumberEntry hUDNumberEntry2 = m_ValidList;
		while (hUDNumberEntry != null)
		{
			PlayAnimation(hUDNumberEntry, bFirst: false);
			if (hUDNumberEntry.m_bStop)
			{
				HUDNumberEntry pNode = hUDNumberEntry;
				if (hUDNumberEntry == m_ValidList)
				{
					m_ValidList = m_ValidList.m_pNext;
					hUDNumberEntry2 = m_ValidList;
				}
				else
				{
					hUDNumberEntry2.m_pNext = hUDNumberEntry.m_pNext;
				}
				hUDNumberEntry = hUDNumberEntry.m_pNext;
				OnErase(pNode);
			}
			else
			{
				hUDNumberEntry2 = hUDNumberEntry;
				hUDNumberEntry = hUDNumberEntry.m_pNext;
			}
		}
		if (m_ValidList == null)
		{
			m_bMeshDirty = true;
		}
		if (m_enableNumber != m_oldEnableNumber)
		{
			m_oldEnableNumber = m_enableNumber;
			m_bMeshDirty = true;
		}
		FillMeshRender();
		if (m_ValidList == null)
		{
			CleanAllMeshRender();
		}
	}

	public void CleanAllMeshRender()
	{
		m_MeshRender.FastClearVertex();
		ReleaseCmmmandBuffer();
	}

	public void AddHudNumber(Vector3 worldPos, Vector3 worldDir, int nType, int nNumber)
	{
		AddHudNumber(worldPos, worldDir, nType, nNumber, Color.white);
	}

	public void AddHudNumber(Vector3 worldPos, Vector3 worldDir, int nType, int nNumber, Color color, float scale = 1f)
	{
		if (!m_enableNumber || HUDGlobal.numTexture == null || nNumber < 0 || nType == 26 || !TryGetHudSetting((EHUDNumberRenderType)nType, out var attrib))
		{
			return;
		}
		HUDNumberEntry hUDNumberEntry = CreateHudNumberEntry(worldPos, worldDir, (EHUDNumberRenderType)nType, attrib, scale);
		if (hUDNumberEntry == null)
		{
			return;
		}
		float num = 0f;
		if (attrib.ShowNumber)
		{
			m_tempNumb.Clear();
			do
			{
				int item = nNumber % 10;
				nNumber /= 10;
				m_tempNumb.Add(item);
			}
			while (nNumber > 0);
			m_tempNumb.Reverse();
			int i = 0;
			for (int size = m_tempNumb.size; i < size; i++)
			{
				int item = m_tempNumb.get_Item(i);
				hUDNumberEntry.PushSprite(num, hUDNumberEntry.LoadSpriteSync(PathConstant.GetHUDSpritePath(HUDGlobal.GetSpriteName(nType, item))), color);
			}
		}
		if (!string.IsNullOrEmpty(attrib.SpriteName))
		{
			hUDNumberEntry.PushSprite(num + attrib.SpeiteOffsetY, hUDNumberEntry.LoadSpriteSync(PathConstant.GetHUDSpritePath(attrib.SpriteName)), color);
		}
		hUDNumberEntry.m_fStartTime = Time.time;
		hUDNumberEntry.m_pNext = m_ValidList;
		m_ValidList = hUDNumberEntry;
		CompleteHudNumberEntry(hUDNumberEntry, attrib);
	}

	public void AddHudSprite(Vector3 worldPos, Vector3 worldDir, string spritePath, float scale = 1f)
	{
		AddHudSprite(worldPos, worldDir, spritePath, Color.white, scale).Forget();
	}

	private async UniTaskVoid AddHudSprite(Vector3 worldPos, Vector3 worldDir, string spritePath, Color color, float scale)
	{
		if (!m_enableNumber || string.IsNullOrEmpty(spritePath) || !TryGetHudSetting(EHUDNumberRenderType.Sprite, out var attrib))
		{
			return;
		}
		HUDNumberEntry pNode = CreateHudNumberEntry(worldPos, worldDir, EHUDNumberRenderType.Sprite, attrib, scale);
		if (pNode == null)
		{
			return;
		}
		pNode.m_fStartTime = Time.time;
		pNode.m_pNext = m_ValidList;
		m_ValidList = pNode;
		int version = pNode.m_Version;
		Sprite sprite = await pNode.LoadSprite(spritePath);
		if (pNode.m_Version == version)
		{
			if (sprite == null)
			{
				pNode.m_bStop = true;
				return;
			}
			pNode.texture = sprite.texture;
			pNode.PushSprite(0f, sprite, color);
			CompleteHudNumberEntry(pNode, attrib);
		}
	}

	private bool TryGetHudSetting(EHUDNumberRenderType hudType, out HUDNumberSetting attrib)
	{
		if (HUDGlobal.hudNumSetting == null || hudType < EHUDNumberRenderType.None || (int)hudType >= HUDGlobal.hudNumSetting.Length)
		{
			attrib = null;
			return false;
		}
		attrib = HUDGlobal.hudNumSetting[(int)hudType];
		return attrib != null;
	}

	private HUDNumberEntry CreateHudNumberEntry(Vector3 worldPos, Vector3 worldDir, EHUDNumberRenderType hudType, HUDNumberSetting attrib, float scale)
	{
		Camera hUDMainCamera = HUDGlobal.GetHUDMainCamera();
		if (hUDMainCamera == null)
		{
			return null;
		}
		HUDNumberEntry hUDNumberEntry = QueryHudNumber((int)hudType);
		hUDNumberEntry.reset();
		hUDNumberEntry.m_nType = (int)hudType;
		hUDNumberEntry.m_nSpriteGap = attrib.SpriteGap;
		hUDNumberEntry.m_vPos = worldPos;
		hUDNumberEntry.m_vMoveDis = attrib.MoveOffset;
		if (attrib.ScreenAlign)
		{
			Vector3 vector = hUDMainCamera.WorldToScreenPoint(worldPos);
			float num = 1f;
			float num2 = 1f;
			if (attrib.ScreenAlignType == HUDAlignType.align_left)
			{
				vector.x = attrib.OffsetX;
				vector.y = attrib.OffsetY;
			}
			else if (attrib.ScreenAlignType == HUDAlignType.align_right)
			{
				vector.x = Screen.width - attrib.OffsetX;
				vector.y = attrib.OffsetY;
			}
			else
			{
				vector.x = (float)Screen.width / 2f + (float)attrib.OffsetX;
				vector.y = attrib.OffsetY;
			}
			vector.x *= num;
			vector.y *= num2;
			hUDNumberEntry.m_vScreenPos = vector;
			hUDNumberEntry.m_vPos = hUDMainCamera.ScreenToWorldPoint(vector);
			hUDNumberEntry.CaleCameraScale(hUDMainCamera.transform.position, scale, (HUDGlobal.CameraNearDist, HUDGlobal.CameraFarDist, HUDGlobal.NumberScaleMin, HUDGlobal.NumberScaleMax));
		}
		else
		{
			if (!m_notSamePos)
			{
				m_scaleValue *= 0.9f;
				m_scaleValue = Mathf.Max(0.8f, m_scaleValue);
				scale *= m_scaleValue;
			}
			else
			{
				m_scaleValue = 1f;
			}
			hUDNumberEntry.m_vScreenPos = hUDMainCamera.WorldToScreenPoint(worldPos);
			hUDNumberEntry.CaleCameraScale(hUDMainCamera.transform.position, scale, (HUDGlobal.CameraNearDist, HUDGlobal.CameraFarDist, HUDGlobal.NumberScaleMin, HUDGlobal.NumberScaleMax));
		}
		hUDNumberEntry.m_ScreenDir = ((Vector2)hUDMainCamera.WorldToScreenPoint(worldPos + worldDir) - (Vector2)hUDMainCamera.WorldToScreenPoint(worldPos)).normalized;
		return hUDNumberEntry;
	}

	private void CompleteHudNumberEntry(HUDNumberEntry pNode, HUDNumberSetting attrib)
	{
		switch (attrib.AlignType)
		{
		case HUDAlignType.align_right:
			pNode.MakeRight();
			break;
		case HUDAlignType.align_center:
			pNode.MakeCenter();
			break;
		default:
			pNode.MakeLeft();
			break;
		}
		OnPush(pNode);
		if (!m_bCaleScreenScale)
		{
			CaleScreenScale();
		}
		PlayAnimation(pNode, bFirst: true);
	}
}
