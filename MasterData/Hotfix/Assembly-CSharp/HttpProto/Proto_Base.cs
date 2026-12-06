using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public abstract class Proto_Base
{
	public int RESULT;

	public long CURRENT_TIME;

	public string ERROR_MESSAGE;

	public string TRACE;

	public ProtData_BlockData BLOCK_INFO;

	public string BUNDLE_VERSION;

	protected WWWForm _form;

	protected Delegate _delegateCreateForm;

	protected JSONObject _json = new JSONObject();

	public virtual bool NeedWaitNet => true;

	public object[] Param_FormFuncArgs { get; set; }

	public string Param_Url { get; set; }

	public string Param_FullUrl { get; set; }

	public int SeqNumberIndex { get; set; }

	public string FormJsonString => _json.ToString();

	public string FormBase64String => Convert.ToBase64String(_form.data);

	public WWWForm GetFrom()
	{
		CreateForm();
		return _form;
	}

	protected internal void CreateForm()
	{
		_json = new JSONObject();
		if ((object)_delegateCreateForm != null)
		{
			_delegateCreateForm.DynamicInvoke(Param_FormFuncArgs);
		}
		else
		{
			_form = new WWWForm();
		}
	}

	protected void AddValue(string in_key, string in_value)
	{
		if (!string.IsNullOrEmpty(in_key))
		{
			string text = ((!string.IsNullOrEmpty(in_value)) ? in_value : string.Empty);
			if (_form == null)
			{
				_form = new WWWForm();
			}
			_form.AddField(in_key, text);
			_json.AddField(in_key, text);
		}
	}

	protected void AddValue(string in_key, int in_value)
	{
		if (!string.IsNullOrEmpty(in_key))
		{
			if (_form == null)
			{
				_form = new WWWForm();
			}
			_form.AddField(in_key, in_value);
			_json.AddField(in_key, in_value);
		}
	}
}
