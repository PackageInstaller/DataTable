using Lens.Framework;

namespace Azur.Gameplay.WorldGraph;

public interface IGraphOperateComponent : IClass
{
	EOperateType GetOperateType();

	void Init(GraphOperateData data);

	void SetParam(GraphOperateData data);

	GraphReturnData GetData(GraphGetParamData data);

	bool Operate(GraphOperateData data, ref GraphOperateReturnData returnData);
}
