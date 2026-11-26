using System.Collections.Generic;
using UnityEngine;

namespace Lens.Framework.Managers;

public class InputRecordConfig : ScriptableObject
{
	public List<RecordAxisValue> recordAxisValues = new List<RecordAxisValue>();

	public List<RecordBoolValue> recordBoolValues = new List<RecordBoolValue>();

	public List<RecordSingleAxisValue> recordSingleAxisValues = new List<RecordSingleAxisValue>();

	public List<RecordEntityLocationValue> recordLocationValues = new List<RecordEntityLocationValue>();

	public List<RecordCameraPOVValue> recordCameraPOVValues = new List<RecordCameraPOVValue>();

	public bool ValidateInputActions(out List<string> errors)
	{
		errors = new List<string>();
		ValidateRecordList(recordAxisValues, "recordAxisValues", errors);
		ValidateRecordList(recordBoolValues, "recordBoolValues", errors);
		ValidateRecordList(recordSingleAxisValues, "recordSingleAxisValues", errors);
		return errors.Count == 0;
	}

	private static void ValidateRecordList(IEnumerable<IInputActionRecord> records, string label, List<string> errors)
	{
		int num = 0;
		foreach (IInputActionRecord record in records)
		{
			if (record == null || !record.Validate())
			{
				errors.Add(label + "[" + num + "]: " + (record?.actionName ?? "<null>"));
			}
			num++;
		}
	}

	public bool Save(List<IRecordValue> list)
	{
		recordAxisValues.Clear();
		recordBoolValues.Clear();
		recordSingleAxisValues.Clear();
		recordLocationValues.Clear();
		recordCameraPOVValues.Clear();
		foreach (IRecordValue item6 in list)
		{
			if (item6 is RecordAxisValue item)
			{
				recordAxisValues.Add(item);
			}
			else if (item6 is RecordBoolValue item2)
			{
				recordBoolValues.Add(item2);
			}
			else if (item6 is RecordSingleAxisValue item3)
			{
				recordSingleAxisValues.Add(item3);
			}
			else if (item6 is RecordEntityLocationValue item4)
			{
				recordLocationValues.Add(item4);
			}
			else if (item6 is RecordCameraPOVValue item5)
			{
				recordCameraPOVValues.Add(item5);
			}
		}
		if (!ValidateInputActions(out var errors))
		{
			LogValidationErrors(errors);
			return false;
		}
		return true;
	}

	public bool SaveOnlyOperation(List<IRecordValue> list)
	{
		recordAxisValues.Clear();
		recordBoolValues.Clear();
		recordSingleAxisValues.Clear();
		recordLocationValues.Clear();
		recordCameraPOVValues.Clear();
		foreach (IRecordValue item4 in list)
		{
			if (item4 is RecordAxisValue item)
			{
				recordAxisValues.Add(item);
			}
			else if (item4 is RecordBoolValue item2)
			{
				recordBoolValues.Add(item2);
			}
			else if (item4 is RecordSingleAxisValue item3)
			{
				recordSingleAxisValues.Add(item3);
			}
		}
		if (!ValidateInputActions(out var errors))
		{
			LogValidationErrors(errors);
			return false;
		}
		return true;
	}

	private static void LogValidationErrors(IEnumerable<string> errors)
	{
		foreach (string error in errors)
		{
			Debug.LogError(error);
		}
	}

	public List<IRecordValue> Load()
	{
		List<IRecordValue> list = new List<IRecordValue>();
		list.AddRange(recordAxisValues);
		list.AddRange(recordBoolValues);
		list.AddRange(recordSingleAxisValues);
		list.AddRange(recordLocationValues);
		list.AddRange(recordCameraPOVValues);
		list.Sort((IRecordValue a, IRecordValue b) => a.frameTime.CompareTo(b.frameTime));
		return list;
	}
}
