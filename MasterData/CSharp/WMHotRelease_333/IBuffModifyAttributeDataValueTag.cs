using System.Collections.Generic;

public interface IBuffModifyAttributeDataValueTag
{
	List<float> GetCurModifyAttributeDataValues();

	void ChangeModifyAttributeDataValues(List<float> values);
}
