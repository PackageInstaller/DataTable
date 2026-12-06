using System.Collections.Generic;
using Framework.Helper;
using UnityEngine;

namespace GameLogic.GameModules.CombatModule;

public class DCombatLinearEffect_star
{
	private class starLinkInfo
	{
		public uint CharacterSerial;

		public string BindPoint;

		public CommonEffect CommonEffect;

		public List<LineRenderer> ListLineRenderer = new List<LineRenderer>();

		public bool IsValid()
		{
			DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(CharacterSerial);
			if (validCombater != null && validCombater.Alive && validCombater.BindChar != null && validCombater.BindChar.ActiveModel != null && !BindPoint.IsNullOrEmpty() && validCombater.BindChar.ActiveModel[BindPoint] != null)
			{
				return true;
			}
			return false;
		}

		public Vector3 GetLineEndPosition()
		{
			if (IsValid())
			{
				return Singleton<DCombatManager>.Get().GetValidCombater(CharacterSerial).BindChar.ActiveModel[BindPoint].transform.position;
			}
			return Vector3.zero;
		}
	}

	private starLinkInfo _rootStar;

	private Dictionary<uint, starLinkInfo> _dictInfo = new Dictionary<uint, starLinkInfo>();

	private List<uint> _tempRemoveKey = new List<uint>();

	private string _effectPath = "";

	private List<uint> _deleteList = new List<uint>();

	public void AddCharId(uint in_charRemoteSerial, uint in_rootRemoteSerial, string in_charBindPoint, string in_rootBindPoint, string in_effectPath)
	{
		if (!in_effectPath.IsNullOrEmpty() && !_dictInfo.ContainsKey(in_charRemoteSerial) && (_rootStar == null || _rootStar.CharacterSerial != in_charRemoteSerial) && !_dictInfo.ContainsKey(in_charRemoteSerial))
		{
			_effectPath = in_effectPath;
			starLinkInfo starLinkInfo2 = new starLinkInfo();
			starLinkInfo2.CharacterSerial = in_charRemoteSerial;
			starLinkInfo2.BindPoint = ((in_charRemoteSerial == in_rootRemoteSerial) ? in_rootBindPoint : in_charBindPoint);
			if (in_charRemoteSerial == in_rootRemoteSerial)
			{
				_rootStar = starLinkInfo2;
			}
			else
			{
				_dictInfo.Add(in_charRemoteSerial, starLinkInfo2);
			}
		}
	}

	public void RemoveCharId(uint in_charRemoteSerial)
	{
		removeChar(in_charRemoteSerial);
	}

	public bool UpdateMe()
	{
		if (_effectPath.IsNullOrEmpty())
		{
			return false;
		}
		if (!MonoSingleton<EffectMgr>.Valid())
		{
			return false;
		}
		if (_rootStar == null)
		{
			return false;
		}
		if (!_rootStar.IsValid())
		{
			removeChar(_rootStar.CharacterSerial);
			return false;
		}
		_tempRemoveKey.Clear();
		foreach (KeyValuePair<uint, starLinkInfo> item in _dictInfo)
		{
			if (!item.Value.IsValid())
			{
				_tempRemoveKey.Add(item.Key);
			}
		}
		for (int i = 0; i < _tempRemoveKey.Count; i++)
		{
			removeChar(_tempRemoveKey.get_Item(i));
		}
		if (_dictInfo.Count == 0)
		{
			return true;
		}
		Vector3 lineEndPosition = _rootStar.GetLineEndPosition();
		foreach (KeyValuePair<uint, starLinkInfo> item2 in _dictInfo)
		{
			if (item2.Value.CommonEffect == null)
			{
				item2.Value.CommonEffect = MonoSingleton<EffectMgr>.Get().PlayEffect(_effectPath, null);
				if (item2.Value.CommonEffect == null)
				{
					item2.Value.CharacterSerial = 0u;
					Debug.LogError("error create linear effect");
					continue;
				}
				LineRenderer[] componentsInChildren = item2.Value.CommonEffect.GetComponentsInChildren<LineRenderer>();
				if (componentsInChildren != null)
				{
					foreach (LineRenderer lineRenderer in componentsInChildren)
					{
						lineRenderer.positionCount = 2;
						item2.Value.ListLineRenderer.Add(lineRenderer);
					}
				}
			}
			else
			{
				for (int k = 0; k < item2.Value.ListLineRenderer.Count; k++)
				{
					LineRenderer lineRenderer2 = item2.Value.ListLineRenderer.get_Item(k);
					lineRenderer2.SetPosition(0, lineEndPosition);
					lineRenderer2.SetPosition(1, item2.Value.GetLineEndPosition());
				}
			}
		}
		return true;
	}

	public void EffectDestroyed(CommonEffect in_effect)
	{
		if (in_effect == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, starLinkInfo> item in _dictInfo)
		{
			if (item.Value.CommonEffect == null || item.Value.CommonEffect == in_effect)
			{
				_deleteList.Add(item.Key);
			}
		}
		for (int i = 0; i < _deleteList.Count; i++)
		{
			uint key = _deleteList.get_Item(i);
			if (_dictInfo.ContainsKey(key))
			{
				_dictInfo.Remove(key);
			}
		}
	}

	public void Term()
	{
		foreach (KeyValuePair<uint, starLinkInfo> item in _dictInfo)
		{
			if (item.Value.CommonEffect != null)
			{
				item.Value.CommonEffect.Term();
			}
		}
		_dictInfo.Clear();
		if (_rootStar != null && _rootStar.CommonEffect != null)
		{
			_rootStar.CommonEffect.Term();
		}
		_rootStar = null;
	}

	private void removeChar(uint in_charId)
	{
		if (_dictInfo.ContainsKey(in_charId))
		{
			if (_dictInfo.get_Item(in_charId).CommonEffect != null)
			{
				_dictInfo.get_Item(in_charId).CommonEffect.Term();
			}
			_dictInfo.Remove(in_charId);
		}
		if (_rootStar != null && _rootStar.CharacterSerial == in_charId)
		{
			if (_rootStar.CommonEffect != null)
			{
				_rootStar.CommonEffect.Term();
			}
			_rootStar = null;
		}
	}
}
