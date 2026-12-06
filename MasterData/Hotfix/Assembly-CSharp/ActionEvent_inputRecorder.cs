using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;

[Serializable]
public class ActionEvent_inputRecorder : ActionEvent
{
	public static readonly char SPLITE_CHAR = '$';

	public float RecordSeconds = 1f;

	public List<string> ListTranslate = new List<string>();

	private Dictionary<int, int> _dictTransLate;

	public Dictionary<int, int> DictTransLate
	{
		get
		{
			if (_dictTransLate == null)
			{
				_dictTransLate = new Dictionary<int, int>();
				for (int i = 0; i < ListTranslate.Count; i++)
				{
					string[] array = ListTranslate.get_Item(i).Split(SPLITE_CHAR);
					if (array.Length == 2)
					{
						int result = 0;
						int result2 = 0;
						int.TryParse(array[0], out result);
						int.TryParse(array[1], out result2);
						if (!_dictTransLate.ContainsKey(result))
						{
							_dictTransLate.Add(result, result2);
						}
					}
				}
			}
			return _dictTransLate;
		}
	}

	public override bool Exec(ActionData in_data)
	{
		Singleton<SignalManager>.Get().Find<Signal_ActionEvent_recordInput>()?.Invoke(in_data, RecordSeconds, DictTransLate);
		return true;
	}

	public override void CopyFrom(ActionEvent in_src)
	{
		base.CopyFrom(in_src);
		if (!(in_src == null))
		{
			ActionEvent_inputRecorder actionEvent_inputRecorder = in_src as ActionEvent_inputRecorder;
			if (actionEvent_inputRecorder != null)
			{
				RecordSeconds = actionEvent_inputRecorder.RecordSeconds;
				ListTranslate = new List<string>(actionEvent_inputRecorder.ListTranslate);
			}
		}
	}
}
