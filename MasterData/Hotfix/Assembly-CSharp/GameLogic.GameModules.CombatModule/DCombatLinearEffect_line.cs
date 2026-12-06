using System.Collections.Generic;
using Framework.Helper;
using UnityEngine;

namespace GameLogic.GameModules.CombatModule;

public class DCombatLinearEffect_line
{
	private class lineLinkInfo
	{
		public uint CharacterSerial;

		public string BindPoint;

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

	private List<lineLinkInfo> _listInfo = new List<lineLinkInfo>();

	private CommonEffect _commonEffect;

	private List<LineRenderer> _listLineRenderer = new List<LineRenderer>();

	private string _effectPath = "";

	public void AddCharId(uint in_charRemoteSerial, string in_charBindPoint, string in_effectPath)
	{
		if (in_effectPath.IsNullOrEmpty())
		{
			return;
		}
		_effectPath = in_effectPath;
		bool flag = false;
		for (int i = 0; i < _listInfo.Count; i++)
		{
			if (_listInfo.get_Item(i).CharacterSerial == in_charRemoteSerial)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			lineLinkInfo lineLinkInfo2 = new lineLinkInfo();
			lineLinkInfo2.CharacterSerial = in_charRemoteSerial;
			lineLinkInfo2.BindPoint = in_charBindPoint;
			_listInfo.Add(lineLinkInfo2);
		}
	}

	public void RemoveCharId(uint in_charRemoteSerial)
	{
		for (int num = _listInfo.Count - 1; num >= 0; num--)
		{
			if (_listInfo.get_Item(num).CharacterSerial == in_charRemoteSerial)
			{
				_listInfo.RemoveAt(num);
				break;
			}
		}
	}

	public bool UpdateMe(bool in_loop)
	{
		if (_effectPath.IsNullOrEmpty())
		{
			return false;
		}
		if (!MonoSingleton<EffectMgr>.Valid())
		{
			return false;
		}
		for (int num = _listInfo.Count - 1; num >= 0; num--)
		{
			if (!_listInfo.get_Item(num).IsValid())
			{
				_listInfo.RemoveAt(num);
			}
		}
		if (_listInfo.Count < 1)
		{
			Term();
			return false;
		}
		if (_commonEffect == null)
		{
			_commonEffect = MonoSingleton<EffectMgr>.Get().PlayEffect(_effectPath, null);
			if (_commonEffect == null)
			{
				_listInfo.Clear();
				Debug.LogError("error create linear effect");
			}
			else
			{
				LineRenderer[] componentsInChildren = _commonEffect.GetComponentsInChildren<LineRenderer>();
				if (componentsInChildren != null)
				{
					foreach (LineRenderer lineRenderer in componentsInChildren)
					{
						lineRenderer.loop = in_loop;
						_listLineRenderer.Add(lineRenderer);
					}
				}
			}
		}
		else
		{
			for (int j = 0; j < _listLineRenderer.Count; j++)
			{
				LineRenderer lineRenderer2 = _listLineRenderer.get_Item(j);
				lineRenderer2.positionCount = _listInfo.Count;
				for (int k = 0; k < _listInfo.Count; k++)
				{
					lineRenderer2.SetPosition(k, _listInfo.get_Item(k).GetLineEndPosition());
				}
			}
		}
		return true;
	}

	public void EffectDestroyed(CommonEffect in_effect)
	{
		if (!(in_effect == null) && _commonEffect == in_effect)
		{
			_listLineRenderer.Clear();
			_commonEffect = null;
		}
	}

	public void Term()
	{
		_listLineRenderer.Clear();
		if (_commonEffect != null)
		{
			_commonEffect.Term();
			_commonEffect = null;
		}
	}
}
