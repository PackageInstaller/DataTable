using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GameAOT;

public class HUDNumberEntry
{
	public Transform m_tf;

	public HUDNumberEntry m_pNext;

	public int m_nType;

	public Vector3 m_vPos;

	public Vector2 m_vScreenPos;

	public Vector2 m_ScreenDir;

	public Vector2 m_vInitOffset;

	public Vector2 m_vMove;

	public Vector2 m_vMoveDis;

	public float m_fAniScale;

	public float m_fScale;

	public float m_fAlpha;

	internal Color m_colorOverlay = Color.white;

	public BetterList<HUDVertex> m_aSprite = new BetterList<HUDVertex>();

	public Texture texture;

	private ResLoader _resLoader;

	public int m_Version;

	public int m_nWidth;

	public int m_nHeight;

	public int m_nSpriteGap;

	public float m_fStartTime;

	public bool m_bStop;

	public void reset()
	{
		m_Version++;
		m_tf = null;
		m_vPos = Vector3.zero;
		m_vScreenPos = Vector2.zero;
		m_ScreenDir = Vector2.one;
		m_vInitOffset = Vector2.zero;
		m_vMove = Vector2.zero;
		m_fScale = 1f;
		m_fAniScale = 1f;
		m_fAlpha = 1f;
		m_colorOverlay = Color.white;
		ReleaseVertex();
		texture = null;
		if (_resLoader != null)
		{
			ResLoader resLoader = _resLoader;
			_resLoader = null;
			resLoader.Put2Pool();
		}
		m_nWidth = 0;
		m_nHeight = 0;
		m_nSpriteGap = 0;
		m_fStartTime = 0f;
		m_bStop = false;
	}

	public void ReleaseVertex()
	{
		for (int num = m_aSprite.size - 1; num >= 0; num--)
		{
			HUDVertex hUDVertex = m_aSprite[num];
			if (hUDVertex.hudMesh != null)
			{
				hUDVertex.hudMesh.EraseHUDVertex(hUDVertex);
			}
			hUDVertex.hudMesh = null;
			hUDVertex.NumSprite = null;
			HUDVertex.ReleaseVertex(hUDVertex);
			m_aSprite[num] = null;
		}
		m_aSprite.Clear();
	}

	public bool UpdateScreenPos(HUDNumberSetting attrib)
	{
		return false;
	}

	public void CaleCameraScale(Vector3 vCameraPos, float scaleRatio, (float, float, float, float) rGlobalData)
	{
		Vector3 vPos = m_vPos;
		float item = rGlobalData.Item1;
		float item2 = rGlobalData.Item2;
		float item3 = rGlobalData.Item3;
		float item4 = rGlobalData.Item4;
		float num = Mathf.Clamp01((Vector3.Distance(vPos, vCameraPos) - item) / (item2 - item));
		float num2 = item3 * num + (1f - num) * item4;
		m_fScale = 1f / num2 * scaleRatio;
	}

	public void PushSprite(float y, Sprite sp, Color color)
	{
		HUDVertex hUDVertex = HUDVertex.QueryVertex();
		hUDVertex.WorldPos = m_vPos;
		hUDVertex.Offset.Set(m_nWidth, y);
		hUDVertex.NumSprite = sp;
		hUDVertex.InitSprite(color);
		m_aSprite.Add(hUDVertex);
		m_nWidth += hUDVertex.width + m_nSpriteGap;
		if (m_nHeight < hUDVertex.height)
		{
			m_nHeight = hUDVertex.height;
		}
	}

	public void MakeLeft()
	{
		m_nWidth -= m_nSpriteGap;
		MoveAll(0f);
	}

	public void MakeCenter()
	{
		m_nWidth -= m_nSpriteGap;
		float fMoveX = (float)m_nWidth * 0.5f;
		MoveAll(fMoveX);
	}

	public void MakeRight()
	{
		m_nWidth -= m_nSpriteGap;
		float fMoveX = m_nWidth;
		MoveAll(fMoveX);
	}

	public async UniTask<Sprite> LoadSprite(string path)
	{
		if (_resLoader == null)
		{
			_resLoader = ResLoader.Create();
		}
		return await _resLoader.LoadABAssetAwait<Sprite>(path);
	}

	public Sprite LoadSpriteSync(string path)
	{
		if (_resLoader == null)
		{
			_resLoader = ResLoader.Create();
		}
		return _resLoader.LoadABAsset<Sprite>(path);
	}

	private void MoveAll(float fMoveX)
	{
		float num = (float)m_nHeight * 0.5f;
		int i = 0;
		for (int size = m_aSprite.size; i < size; i++)
		{
			float num2 = m_aSprite[i].height;
			m_aSprite[i].Offset.x -= fMoveX;
			m_aSprite[i].Offset.y -= num2 * 0.5f - num;
		}
	}
}
