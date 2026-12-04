using System;
using CSnap.Client.Flows;
using cfg.client;

namespace CSnap.Client;

[LobbyGuideNode(typeof(Flow_Guide_Condition_CheckCondition))]
public class LobbyGuide_CheckCondition : LobbyGuideStepNodeBase
{
	private int[] _conditionIds;

	private int[][] _conditionParams;

	protected override void OnDeserialize(GuideNode tbData)
	{
		base.OnDeserialize(tbData);
		if (tbData == null || string.IsNullOrEmpty(tbData.StringParam1))
		{
			_conditionIds = Array.Empty<int>();
			_conditionParams = Array.Empty<int[]>();
			return;
		}
		string[] array = tbData.StringParam1.Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries);
		int num = array.Length;
		_conditionIds = new int[num];
		_conditionParams = new int[num][];
		for (int i = 0; i < num; i++)
		{
			string text = array[i];
			if (string.IsNullOrWhiteSpace(text))
			{
				_conditionIds[i] = 0;
				_conditionParams[i] = Array.Empty<int>();
				continue;
			}
			string[] array2 = text.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
			int result;
			if (array2.Length == 0)
			{
				_conditionIds[i] = 0;
				_conditionParams[i] = Array.Empty<int>();
			}
			else if (int.TryParse(array2[0], out result))
			{
				_conditionIds[i] = result;
				if (array2.Length > 1)
				{
					int num2 = array2.Length - 1;
					int[] array3 = new int[num2];
					int num3 = 0;
					for (int j = 1; j < array2.Length; j++)
					{
						if (int.TryParse(array2[j], out var result2))
						{
							array3[num3++] = result2;
						}
						else
						{
							Error("[LobbyGuide_CheckCondition] 解析conditionParam失败 condition:" + text + " paramStr:" + array2[j]);
						}
					}
					if (num3 != num2)
					{
						if (num3 == 0)
						{
							_conditionParams[i] = Array.Empty<int>();
							continue;
						}
						int[] array4 = new int[num3];
						Array.Copy(array3, 0, array4, 0, num3);
						_conditionParams[i] = array4;
					}
					else
					{
						_conditionParams[i] = array3;
					}
				}
				else
				{
					_conditionParams[i] = Array.Empty<int>();
				}
			}
			else
			{
				Error("[LobbyGuide_CheckCondition] 解析conditionId失败 condition:" + text);
				_conditionIds[i] = 0;
				_conditionParams[i] = Array.Empty<int>();
			}
		}
	}

	protected override void OnStart()
	{
		base.OnStart();
		int[] arg = _conditionIds ?? Array.Empty<int>();
		int[][] arg2 = _conditionParams ?? Array.Empty<int[]>();
		Signals.Get<CheckConditionSignal>().Dispatch(arg, arg2, CallBack);
	}

	protected override void OnReset()
	{
		base.OnReset();
		_conditionIds = null;
		_conditionParams = null;
	}

	private void CallBack(bool success)
	{
		if (success)
		{
			DoOutput("Out");
		}
		else
		{
			DoOutput("Failure");
		}
	}
}
