using Amazon.DynamoDBv2.Model;
using ConfirmationAppApi.DTOs;
using ConfirmationAppApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace ConfirmationAppApi.Endpoints
{
    public static class InviteEndpoint 
    {
        public static RouteGroupBuilder MapInviteEndpoints(this RouteGroupBuilder group)
        {

            group.MapGet("/", GetAllInvitations)
                .WithName("GetAllInvitations");

            group.MapGet("/{id}", GetInviteById)
                .WithName("GetConfirmationsById");

            group.MapPut("/{id}", UpdateInviteById)
                .WithName("UpdateInviteById");
            return group;
        }

        private static async Task<IResult> GetAllInvitations([FromServices] IInviteService service)
        {
            var invites = await service.GetAllInvitesAsync();
            return Results.Ok(invites);
        }

        private static async Task<IResult> GetInviteById(string id, [FromServices] IInviteService service)
        {
            var invite = await service.GetByIdAsync(id);
            if (invite == null)
            {
                return Results.NotFound();
            }

            return Results.Ok(invite);
        }
        private static async Task<IResult> UpdateInviteById(string id, [FromBody]UpdateInviteRequest request, [FromServices] IInviteService service)
        {
            try
            {
                await service.UpdateAsync(id, request);
                return Results.NoContent();
            }
            catch (ConditionalCheckFailedException)
            {
                return Results.NotFound();
            }
            catch (Exception)
            {
                return Results.BadRequest();
            }

        }

    }
}
