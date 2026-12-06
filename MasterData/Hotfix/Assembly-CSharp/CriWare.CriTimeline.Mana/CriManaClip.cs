using System.IO;
using UnityEngine;
using UnityEngine.Playables;

namespace CriWare.CriTimeline.Mana;

public class CriManaClip : CriManaClipBase
{
	public string m_moviePath = "";

	public TextAsset m_movieData;

	public CriManaBehaviour m_manaBehaviour = new CriManaBehaviour();

	public override string MoviePath => m_moviePath;

	public override byte[] MovieData
	{
		get
		{
			if (!(m_movieData == null))
			{
				return m_movieData.bytes;
			}
			return null;
		}
	}

	public override string MovieName
	{
		get
		{
			if (!(m_movieData != null))
			{
				return Path.GetFileNameWithoutExtension(m_moviePath);
			}
			return m_movieData.name;
		}
	}

	public override int DataId
	{
		get
		{
			if (m_movieData == null)
			{
				Debug.LogError("[CRIWARE] This property is undefined when the movie is referenced by its file path.");
				return 0;
			}
			return m_movieData.GetInstanceID();
		}
	}

	public override Playable CreatePlayable(PlayableGraph AGPJGJBJACB, GameObject AGFOOEIJDHF)
	{
		return ScriptPlayable<CriManaBehaviour>.Create(AGPJGJBJACB, m_manaBehaviour);
	}
}
