local Class = require("ejoysdk_lua.ejoysdk_class")
local ImplClass = require("ejoysdk_lua.chat.ejoysdk_chat_model_impl")
local E_UTILS = require("ejoysdk_lua.ejoysdk_utils")
local M = Class:Inherit("chat_model")

function M:_init(handler, init_param)
  self.impl = ImplClass:New(handler, init_param)
end

function M:tick()
  self.impl:tick()
end

function M:add_callback(task_id, func)
  return self.impl:add_callback(task_id, func)
end

function M:rpc_call(_params, cb)
  return self.impl:rpc_call(_params, cb)
end

function M:get_session_msg(iter_data, search_direction, max_msg_count, options)
  return self.impl:get_session_msg(iter_data, search_direction, max_msg_count, options)
end

function M:get_to_user_session_id(user_id)
  return self.impl:get_to_user_session_id(user_id)
end

function M:get_system_session_id()
  return self.impl:get_system_session_id()
end

function M:send_rich_text(session_id, data, at_list, quote_msg_ids)
  return self.impl:send_rich_text(session_id, data, at_list, quote_msg_ids)
end

function M:send(session_id, content, at_list, quote_msg_ids)
  return self.impl:send("send", session_id, content, at_list, quote_msg_ids)
end

function M:resend(send_id)
  return self.impl:resend(send_id)
end

function M:send_mock(session_id, content, at_list, quote_msg_ids)
  return self.impl:send_mock(session_id, content, at_list, quote_msg_ids)
end

function M:send_rich_text_mock(session_id, data, at_list, quote_msg_ids)
  return self.impl:send_rich_text_mock(session_id, data, at_list, quote_msg_ids)
end

function M:reply_msg(session_id, msg_id, reply_data)
  return self.impl:reply_msg(session_id, msg_id, reply_data)
end

function M:get_msg_res(session_id, query, limit, skip)
  return self.impl:get_msg_res(session_id, query, limit, skip)
end

function M:recall_msg(_params)
  return self.impl:recall_msg(_params)
end

function M:create_to_user_session(to_id)
  return self.impl:create_to_user_session(to_id)
end

function M:refresh_session_new_info(_session_id)
  return self.impl:refresh_session_new_info(_session_id)
end

function M:set_msg_received(session_id, received_ts)
  return self.impl:set_msg_received(session_id, received_ts)
end

function M:create_group(members, invite_msg, info, attr)
  return self.impl:create_group(members, invite_msg, info, attr)
end

function M:add_group_member(adds, invite_msg, group_id)
  return self.impl:add_group_member(adds, invite_msg, group_id)
end

function M:reply_add_group_member(reply_msg, is_agree, group_id, inviter_user_id)
  return self.impl:reply_add_group_member(reply_msg, is_agree, group_id, inviter_user_id)
end

function M:remove_group_member(removes, remove_msg, group_id)
  return self.impl:remove_group_member(removes, remove_msg, group_id)
end

function M:update_group(info, group_id, attr)
  return self.impl:update_group(info, group_id, attr)
end

function M:audit_group_reserve_member(_params, cb)
  return self.impl:audit_group_reserve_member(_params, cb)
end

function M:get_group_reserve_member(_params, cb)
  return self.impl:get_group_reserve_member(_params, cb)
end

function M:delete_group(group_id)
  return self.impl:delete_group(group_id)
end

function M:exit_group(group_id)
  return self.impl:exit_group(group_id)
end

function M:get_group_be_invited_history()
  return self.impl:get_group_be_invited_history()
end

function M:report_msg(report_type_id, report_desc, session_id, msg_id)
  return self.impl:report_msg(report_type_id, report_desc, session_id, msg_id)
end

function M:get_chat_config()
  return self.impl:get_chat_config()
end

function M:set_chat_config(chat_config)
  return self.impl:set_chat_config(chat_config)
end

function M:get_user_group_broker_info(query)
  return self.impl:get_user_group_broker_info(query)
end

function M:switch_group_id(group_broker_id, group_id)
  return self.impl:switch_group_id(group_broker_id, group_id)
end

function M:set_receiving_groups(groups)
  return self.impl:set_receiving_groups(groups)
end

function M:delete_msg(session_id, msg_ids)
  return self.impl:delete_msg(session_id, msg_ids)
end

function M:clean_session_msg(session_id, ts)
  return self.impl:clean_session_msg(session_id, ts)
end

function M:get_player_latest_at_msgs(cb)
  return self.impl:get_player_latest_at_msgs(cb)
end

function M:ignore(ignore_data)
  return self.impl:ignore(ignore_data)
end

function M:unignore(unignore_data)
  return self.impl:unignore(unignore_data)
end

function M:is_ignore_session(session_id)
  return self.impl:is_ignore_session(session_id)
end

function M:get_ignore_data()
  return self.impl:get_ignore_data()
end

function M:async_get_my_groups(cb)
  self.impl:async_get_my_groups(cb)
end

function M:get_sessions()
  return self.impl:get_sessions()
end

function M:destroy()
  self.impl:destroy()
end

function M:add_mock_system_group_msg(data)
  self.impl:add_mock_system_group_msg(data)
end

function M:_get_impl()
  return self.impl
end

function M:report_msg_show(param)
  self.impl:report_msg_show(param)
end

function M:is_msg_visible(msg)
  return self.impl:is_msg_visible(msg)
end

function M:get_user_face(_params)
  return self.impl:get_user_face(_params)
end

function M:get_group_cache(group_id)
  return self.impl:get_group_cache(group_id)
end

function M:set_session_attr(session_attrs)
  return self.impl:set_session_attr(session_attrs)
end

function M:send_images(session_id, picker_params, compress_params, image_process_fail_cb)
  self.impl:send_images(session_id, picker_params, compress_params, image_process_fail_cb)
end

E_UTILS.do_export_wrapping(M, "chat")
return M
