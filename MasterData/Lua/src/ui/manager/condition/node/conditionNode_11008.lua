local this = class("conditionNode_11008", require(L_R.condition .. "conditionNode"))

function this.checkFunc(condition)
  local scienceId = condition[2]
  return false
end

function this.descFunc(key, codData)
  local name = ""
  return L_Lang:get(key, {sciencename = name})
end

return this
