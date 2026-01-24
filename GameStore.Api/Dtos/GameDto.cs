namespace GameStore.Api.Dtos;

// Un DTO es un contrato entre el cliente y el servidor ya que representa  
// un acuerdo compartido sobre cómo se transferirán y utilizarán los datos.
public record GameDto (
    int Id,
    string Name,
    string Genre,
    decimal Price,
    DateOnly ReleaseDate
);
